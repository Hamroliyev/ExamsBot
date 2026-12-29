// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public List<UserRow> Teachers { get; private set; } = new List<UserRow>();
        public List<UserRow> StudentsToAdd { get; private set; } = new List<UserRow>();

        public async Task<IActionResult> OnGetAsync(Guid id, string month)
        {
            Detail = await this.adminPanelOrchestrationService
                .RetrieveGroupDetailAsync(id, PanelFormat.ParseMonth(month));

            if (Detail is null)
            {
                return NotFound();
            }

            Teachers = await this.adminPanelOrchestrationService.RetrieveTeacherOptionsAsync();
            StudentsToAdd = await this.adminPanelOrchestrationService.RetrieveStudentOptionsAsync(id);

            return Page();
        }

        public async Task<IActionResult> OnPostRenameAsync(Guid id, string name, string month)
        {
            Report(
                await this.adminPanelOrchestrationService.RenameGroupAsync(id, name),
                message: "Guruh nomi o'zgartirildi.",
                error: "Nomni o'zgartirib bo'lmadi: nom bo'sh yoki 100 belgidan uzun.");

            return RedirectToPage(new { id, month });
        }

        public async Task<IActionResult> OnPostTeacherAsync(Guid id, Guid teacherId, string month)
        {
            Report(
                await this.adminPanelOrchestrationService.ChangeGroupTeacherAsync(id, teacherId),
                message: "O'qituvchi o'zgartirildi.",
                error: "O'qituvchini o'zgartirib bo'lmadi.");

            return RedirectToPage(new { id, month });
        }

        public async Task<IActionResult> OnPostAddStudentAsync(Guid id, Guid studentId, string month)
        {
            Report(
                await this.adminPanelOrchestrationService.AddStudentToGroupAsync(id, studentId),
                message: "O'quvchi guruhga qo'shildi. Unga botda xabar yuborildi.",
                error: "O'quvchini qo'shib bo'lmadi.");

            return RedirectToPage(new { id, month });
        }

        public async Task<IActionResult> OnPostRemoveStudentAsync(Guid id, Guid studentId, string month)
        {
            Report(
                await this.adminPanelOrchestrationService.RemoveStudentFromGroupAsync(id, studentId),
                message: "O'quvchi guruhdan chiqarildi. Unga botda xabar yuborildi.",
                error: "O'quvchini chiqarib bo'lmadi.");

            return RedirectToPage(new { id, month });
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
