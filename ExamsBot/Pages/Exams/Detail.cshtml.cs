// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Mvc;

namespace ExamsBot.Pages.Exams
{
    public class DetailModel : AdminPageModel
    {
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public DetailModel(IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public ExamDetailView Detail { get; private set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Detail = await this.adminPanelOrchestrationService.RetrieveExamDetailAsync(id);

            return Detail is null ? NotFound() : Page();
        }

        public async Task<IActionResult> OnGetCsvAsync(Guid id)
        {
            ExamDetailView detail =
                await this.adminPanelOrchestrationService.RetrieveExamDetailAsync(id);

            if (detail is null)
            {
                return NotFound();
            }

            var csv = new CsvFile("O'rin", "O'quvchi", "Telefon", "To'g'ri", "Savollar", "Natija (%)", "Xato savollar", "Topshirgan");

            foreach (ExamResultRow result in detail.Results)
            {
                csv.AddRow(
                    result.Rank,
                    result.StudentName,
                    result.PhoneNumber,
                    result.CorrectCount,
                    result.TotalQuestions,
                    result.ScorePercentage,
                    string.Join(" ", result.WrongQuestionNumbers),
                    PanelFormat.Moment(result.SubmittedAt));
            }

            return File(csv.ToBytes(), CsvFile.ContentType, $"test-{detail.Exam.TestKey}-natijalar.csv");
        }
    }
}
