// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages
{
    public class SettingsModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public SettingsModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public SettingsView Settings { get; private set; }

        public async Task OnGetAsync() =>
            Settings = await this.adminPanelOrchestrationService.RetrieveSettingsAsync();

        public async Task<IActionResult> OnPostAsync(string paymentDetails, string contactInfo)
        {
            bool isSaved = await this.adminPanelOrchestrationService
                .SaveSettingsAsync(paymentDetails, contactInfo);

            Report(
                isSaved,
                message: "Sozlamalar saqlandi.",
                error: "Saqlab bo'lmadi: har bir matn 1000 belgidan oshmasligi kerak.");

            return RedirectToPage();
        }
    }
}
