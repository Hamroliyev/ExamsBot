// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages.Appeals
{
    public class DetailModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public DetailModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public AppealRow Appeal { get; private set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Appeal = await this.adminPanelOrchestrationService.RetrieveAppealAsync(id);

            return Appeal is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnPostAnswerAsync(Guid id, string answerText)
        {
            bool isAnswered = await this.adminPanelOrchestrationService
                .AnswerAppealAsync(AdminId, id, answerText);

            Report(
                isAnswered,
                message: "Javob yuborildi.",
                error: "Javobni yuborib bo'lmadi: murojaat allaqachon ko'rib chiqilgan yoki matn bo'sh.");

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostCloseAsync(Guid id)
        {
            bool isClosed = await this.adminPanelOrchestrationService.CloseAppealAsync(AdminId, id);

            Report(
                isClosed,
                message: "Murojaat yopildi.",
                error: "Murojaat allaqachon ko'rib chiqilgan.");

            return RedirectToPage(new { id });
        }
    }
}
