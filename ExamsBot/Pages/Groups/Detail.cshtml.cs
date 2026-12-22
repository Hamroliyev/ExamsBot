// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using ExamsBot.Services.Processings.Payments;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages.Groups
{
    public class DetailModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public DetailModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public GroupDetailView Detail { get; private set; }

        public async Task<IActionResult> OnGetAsync(Guid id, string month)
        {
            Detail = await this.adminPanelOrchestrationService
                .RetrieveGroupDetailAsync(id, PanelFormat.ParseMonth(month));

            return Detail is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostFeeAsync(Guid id, string monthlyFee, string month)
        {
            bool isSaved = PaymentAmount.TryParse(monthlyFee, out decimal fee)
                && await this.adminPanelOrchestrationService.SetGroupFeeAsync(id, fee);

            Report(
                isSaved,
                message: "Oylik to'lov saqlandi.",
                error: "Summa noto'g'ri. Faqat raqam kiriting, masalan: 400000");

            return RedirectToPage(new { id, month });
        }
    }
}
