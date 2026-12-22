// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Payments;
using ExamsBot.Services.Orchestrations.AdminPanels;
using ExamsBot.Services.Processings.Payments;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages
{
    public class PaymentsModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public PaymentsModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public PaymentsView View { get; private set; }

        public async Task OnGetAsync(string month) =>
            View = await this.adminPanelOrchestrationService
                .RetrievePaymentsAsync(PanelFormat.ParseMonth(month));

        // target is "<groupId>|<studentId>", as offered by the page's student list
        public async Task<IActionResult> OnPostAddAsync(string target, string amount, string month)
        {
            string[] ids = (target ?? string.Empty).Split('|');

            bool isRecorded = ids.Length == 2
                && Guid.TryParse(ids[0], out Guid groupId)
                && Guid.TryParse(ids[1], out Guid studentId)
                && PaymentAmount.TryParse(amount, out decimal parsedAmount)
                && await this.adminPanelOrchestrationService.RecordPaymentAsync(
                    AdminId,
                    groupId,
                    studentId,
                    PanelFormat.ParseMonth(month),
                    parsedAmount);

            Report(
                isRecorded,
                message: "To'lov qayd qilindi. O'quvchi va ota-onasiga xabar yuborildi.",
                error: "To'lovni kiritib bo'lmadi. O'quvchini tanlang va summani raqam bilan yozing.");

            return RedirectToPage(new { month });
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid paymentId, string month)
        {
            bool isRemoved = await this.adminPanelOrchestrationService.RemovePaymentAsync(paymentId);

            Report(
                isRemoved,
                message: "To'lov yozuvi o'chirildi.",
                error: "To'lov yozuvi topilmadi.");

            return RedirectToPage(new { month });
        }

        public async Task<IActionResult> OnGetCsvAsync(string month)
        {
            PaymentsView view = await this.adminPanelOrchestrationService
                .RetrievePaymentsAsync(PanelFormat.ParseMonth(month));

            var csv = new CsvFile("Guruh", "O'quvchi", "Telefon", "Oylik to'lov", "To'langan", "Qarz");

            foreach (PaymentLedgerRow row in view.Ledger)
            {
                csv.AddRow(
                    row.Group.Name,
                    row.Student.FullName,
                    row.Student.PhoneNumber,
                    row.Group.MonthlyFee,
                    row.Paid,
                    row.Debt);
            }

            return File(
                csv.ToBytes(),
                CsvFile.ContentType,
                $"tolovlar-{PanelFormat.MonthParameter(view.Month)}.csv");
        }
    }
}
