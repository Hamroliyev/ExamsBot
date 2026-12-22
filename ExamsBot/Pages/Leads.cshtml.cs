// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Leads;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages
{
    public class LeadsModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public LeadsModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        // The status tab being shown; null shows every lead
        [BindProperty(SupportsGet = true)]
        public LeadStatus? Status { get; set; }

        public List<LeadRow> Leads { get; private set; } = new List<LeadRow>();

        public async Task OnGetAsync() =>
            Leads = await this.adminPanelOrchestrationService.RetrieveLeadsAsync(Status);

        public async Task<IActionResult> OnPostAddAsync(string fullName, string phoneNumber, string interest)
        {
            bool isAdded = await this.adminPanelOrchestrationService
                .AddLeadAsync(fullName, phoneNumber, interest);

            Report(
                isAdded,
                message: "Lid qo'shildi.",
                error: "Lidni qo'shib bo'lmadi: ism-familiya va telefon raqami kerak.");

            return RedirectToPage(new { status = Status });
        }

        public async Task<IActionResult> OnPostUpdateAsync(Guid leadId, LeadStatus newStatus, string note)
        {
            // A value that could not be read (an unknown status) leaves newStatus at its default,
            // so it must be refused here instead of being saved as "New"
            bool isUpdated = ModelState.IsValid
                && await this.adminPanelOrchestrationService
                    .UpdateLeadAsync(AdminId, leadId, newStatus, note);

            Report(
                isUpdated,
                message: "Lid saqlandi.",
                error: "Lidni saqlab bo'lmadi.");

            return RedirectToPage(new { status = Status });
        }

        public async Task<IActionResult> OnGetCsvAsync()
        {
            List<LeadRow> leads = await this.adminPanelOrchestrationService.RetrieveLeadsAsync(Status);
            var csv = new CsvFile("Vaqti", "Ism-familiya", "Telefon", "Nimaga qiziqadi", "Manba", "Holati", "Izoh");

            foreach (LeadRow lead in leads)
            {
                csv.AddRow(
                    PanelFormat.Moment(lead.CreatedAt),
                    lead.FullName,
                    lead.PhoneNumber,
                    lead.Interest,
                    PanelFormat.LeadSourceName(lead.Source),
                    PanelFormat.LeadStatusName(lead.Status),
                    lead.Note);
            }

            return File(csv.ToBytes(), CsvFile.ContentType, "lidlar.csv");
        }
    }
}
