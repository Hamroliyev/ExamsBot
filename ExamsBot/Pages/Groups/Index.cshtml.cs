// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages.Groups
{
    public class IndexModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public IndexModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public List<GroupRow> Groups { get; private set; } = new List<GroupRow>();

        public List<UserRow> Teachers { get; private set; } = new List<UserRow>();

        public async Task OnGetAsync()
        {
            Groups = await this.adminPanelOrchestrationService.RetrieveGroupsAsync();
            Teachers = await this.adminPanelOrchestrationService.RetrieveTeacherOptionsAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync(string name, Guid teacherId)
        {
            Guid? groupId = await this.adminPanelOrchestrationService.CreateGroupAsync(teacherId, name);

            Report(
                groupId is not null,
                message: "Guruh yaratildi.",
                error: "Guruhni yaratib bo'lmadi: nom (100 belgigacha) va o'qituvchi kerak.");

            return groupId is null
                ? RedirectToPage()
                : RedirectToPage("/Groups/Detail", new { id = groupId });
        }
    }
}
