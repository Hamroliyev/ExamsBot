// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages
{
    public class UserDetailModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public UserDetailModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public UserDetailView Detail { get; private set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Detail = await this.adminPanelOrchestrationService.RetrieveUserDetailAsync(id);

            return Detail is null ? NotFound() : Page();
        }
    }
}
