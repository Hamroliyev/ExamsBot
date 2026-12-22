// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages
{
    public class UsersModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public UsersModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        [BindProperty(SupportsGet = true, Name = "q")]
        public string Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public TelegramUserRole? Role { get; set; }

        public List<UserRow> Users { get; private set; } = new List<UserRow>();

        public async Task OnGetAsync() =>
            Users = await this.adminPanelOrchestrationService.RetrieveUsersAsync(Search, Role);

        public async Task<IActionResult> OnPostRoleAsync(Guid userId, TelegramUserRole newRole)
        {
            // A value that could not be read (an unknown role) leaves newRole at its default,
            // so it must be refused here instead of turning the user into a student
            bool isChanged = ModelState.IsValid
                && await this.adminPanelOrchestrationService
                    .ChangeUserRoleAsync(userId, newRole);

            Report(
                isChanged,
                message: "Rol o'zgartirildi. Foydalanuvchiga botda xabar yuborildi.",
                error: "Rolni o'zgartirib bo'lmadi.");

            return RedirectToPage(new { q = Search, role = Role });
        }
    }
}
