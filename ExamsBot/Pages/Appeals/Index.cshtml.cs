// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Appeals;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages.Appeals
{
    public class IndexModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public IndexModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        [BindProperty(SupportsGet = true)]
        public AppealStatus? Status { get; set; }

        public List<AppealRow> Appeals { get; private set; } = new List<AppealRow>();

        public async Task OnGetAsync() =>
            Appeals = await this.adminPanelOrchestrationService.RetrieveAppealsAsync(Status);
    }
}
