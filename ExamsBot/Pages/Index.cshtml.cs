// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;

namespace ExamsBot.Pages
{
    public class IndexModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public IndexModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public DashboardView Dashboard { get; private set; }

        public async Task OnGetAsync() =>
            Dashboard = await this.adminPanelOrchestrationService.RetrieveDashboardAsync();
    }
}
