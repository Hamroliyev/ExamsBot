// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;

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

        public async Task OnGetAsync() =>
            Groups = await this.adminPanelOrchestrationService.RetrieveGroupsAsync();
    }
}
