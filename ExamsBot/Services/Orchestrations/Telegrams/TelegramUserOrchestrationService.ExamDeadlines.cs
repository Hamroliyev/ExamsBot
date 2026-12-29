// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        // Deadline choices offered to the teacher; the value is what the button carries
        private const string NoDeadlineOption = "none";
        private const string OneHourOption = "1h";
        private const string ThreeHoursOption = "3h";
        private const string TodayOption = "today";
        private const string TomorrowOption = "tomorrow";
        private const string ThreeDaysOption = "3d";

        // Teacher: choose when the exam stops accepting answers
        private async ValueTask ShowExamDeadlineOptionsAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            if (exam.Status != ExamStatus.Published)
            {
                await SendAsync(user, BotTexts.ExamAlreadyClosed);

                return;
            }

            (string Label, string Option)[] options =
            {
                (BotTexts.DeadlineInOneHour, OneHourOption),
                (BotTexts.DeadlineInThreeHours, ThreeHoursOption),
                (BotTexts.DeadlineTodayEvening, TodayOption),
                (BotTexts.DeadlineTomorrowEvening, TomorrowOption),
                (BotTexts.DeadlineInThreeDays, ThreeDaysOption),
                (BotTexts.NoDeadline, NoDeadlineOption)
            };

            await SendAsync(
                user,
                BotTexts.ChooseExamDeadline(exam.ExamName),
                InlineList(options.Select(option => (
                    option.Label,
                    $"{CallbackActions.SetExamDeadline}:{examId:N}:{option.Option}"))));
        }

        // argument is "<examId>:<option>"
        private async ValueTask SetExamDeadlineAsync(TelegramUser user, string argument)
        {
            string[] parts = argument.Split(':');

            if (parts.Length != 2 || !Guid.TryParseExact(parts[0], "N", out Guid examId))
            {
                return;
            }

            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            if (exam.Status != ExamStatus.Published)
            {
                await SendAsync(user, BotTexts.ExamAlreadyClosed);

                return;
            }

            DateTime utcNow = DateTime.UtcNow;

            if (!TryResolveDeadline(parts[1], utcNow, out DateTime? deadline))
            {
                return;
            }

            await this.examProcessingService.SetDeadlineAsync(examId, deadline);
            await SendAsync(user, BotTexts.ExamDeadlineSet(exam.ExamName, deadline));

            if (deadline is null)
            {
                return;
            }

            // Those who still have to answer are told how much time they have
            foreach (TelegramUser student in await RetrievePendingStudentsAsync(examId))
            {
                await TryNotifyAsync(
                    student,
                    BotTexts.ExamDeadlineNotice(exam.ExamName, deadline.Value),
                    InlineList(new[]
                    {
                        (BotTexts.SubmitAnswersButton,
                            Callback(CallbackActions.SubmitExam, examId))
                    }));
            }
        }

        // Called by the scheduler: exams whose deadline has passed are closed exactly as if
        // the teacher had pressed "close", and the teacher is told. Returns how many were closed.
        public async ValueTask<int> CloseExpiredExamsAsync(DateTime utcNow)
        {
            List<Exam> expiredExams = await this.examProcessingService
                .RetrieveExpiredExamsAsync(utcNow);

            foreach (Exam exam in expiredExams)
            {
                Exam closedExam = await this.examProcessingService.CloseExamAsync(exam.ExamId);

                List<Result> results = await this.resultProcessingService
                    .RetrieveResultsByExamIdAsync(exam.ExamId);

                TelegramUser teacher = await this.telegramUserProcessingService
                    .RetrieveTelegramUserByIdAsync(exam.CreatedByTeacherId);

                if (teacher is not null)
                {
                    await TryNotifyAsync(
                        teacher,
                        BotTexts.ExamClosedByDeadline(exam.ExamName, results.Count));
                }

                await SendExamReportToParentsAsync(closedExam);
            }

            return expiredExams.Count;
        }

        // Evening deadlines are 23:59 in Tashkent, whatever the server's own clock is
        private static bool TryResolveDeadline(string option, DateTime utcNow, out DateTime? deadline)
        {
            DateTime endOfToday = BotClock.TashkentDate(utcNow).AddHours(23).AddMinutes(59);

            deadline = option switch
            {
                OneHourOption => utcNow.AddHours(1),
                ThreeHoursOption => utcNow.AddHours(3),
                TodayOption => BotClock.ToUtc(endOfToday),
                TomorrowOption => BotClock.ToUtc(endOfToday.AddDays(1)),
                ThreeDaysOption => BotClock.ToUtc(endOfToday.AddDays(3)),
                _ => null
            };

            return deadline is not null || option == NoDeadlineOption;
        }
    }
}
