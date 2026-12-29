// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Processings.Exams;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        // Teacher: who was given the exam but has not submitted it yet
        private async ValueTask ShowExamNonSubmittersAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            List<TelegramUser> pendingStudents = await RetrievePendingStudentsAsync(examId);

            if (pendingStudents.Count == 0)
            {
                await SendAsync(user, BotTexts.NobodyIsPending);

                return;
            }

            List<string> names = pendingStudents
                .Take(MaxListedRows)
                .Select(student => student.FullName)
                .ToList();

            // Reminding makes sense only while answers are still accepted
            await SendAsync(
                user,
                BotTexts.ExamNonSubmitters(exam.ExamName, names),
                this.examProcessingService.IsOpen(exam)
                    ? InlineList(new[]
                    {
                        (BotTexts.RemindNonSubmittersButton,
                            Callback(CallbackActions.RemindExam, examId))
                    })
                    : null);
        }

        private async ValueTask RemindExamNonSubmittersAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            if (!this.examProcessingService.IsOpen(exam))
            {
                await SendAsync(user, BotTexts.ExamAlreadyClosed);

                return;
            }

            List<TelegramUser> pendingStudents = await RetrievePendingStudentsAsync(examId);

            foreach (TelegramUser student in pendingStudents)
            {
                // The same button as under the "new exam" notice: one tap to start answering
                await TryNotifyAsync(
                    student,
                    BotTexts.ExamReminder(exam.ExamName, exam.QuestionCount),
                    InlineList(new[]
                    {
                        (BotTexts.SubmitAnswersButton,
                            Callback(CallbackActions.SubmitExam, exam.ExamId))
                    }));
            }

            await SendAsync(user, BotTexts.ExamRemindersSent(pendingStudents.Count));
        }

        // Teacher: which questions the class got wrong, hardest first
        private async ValueTask ShowExamQuestionAnalysisAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            List<Result> results = await this.resultProcessingService
                .RetrieveResultsByExamIdAsync(examId);

            if (results.Count == 0)
            {
                await SendAsync(user, BotTexts.NoResultsYet);

                return;
            }

            List<string> lines = AnswerSheet
                .AnalyzeQuestions(exam.CorrectAnswers, results.Select(result => result.StudentAnswers))
                .OrderBy(question => question.CorrectCount)
                .ThenBy(question => question.Number)
                .Select(question => BotTexts.QuestionAnalysisLine(
                    number: question.Number,
                    correctCount: question.CorrectCount,
                    answerCount: results.Count,
                    correctAnswer: question.CorrectAnswer,
                    mostCommonWrongAnswer: question.MostCommonWrongAnswer))
                .ToList();

            foreach (string message in BotTexts.SplitIntoMessages(
                BotTexts.QuestionAnalysisTitle(exam.ExamName, results.Count),
                lines,
                separator: "\n"))
            {
                await SendAsync(user, message);
            }
        }

        // Students the exam was assigned to who have not used any attempt, by name
        private async ValueTask<List<TelegramUser>> RetrievePendingStudentsAsync(Guid examId)
        {
            List<StudentAssignment> assignments = await this.studentAssignmentProcessingService
                .RetrieveStudentAssignmentsByExamIdAsync(examId);

            List<TelegramUser> students = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(assignments
                    .Where(assignment => assignment.AttemptsUsed == 0)
                    .Select(assignment => assignment.StudentId));

            return students.OrderBy(student => student.FullName).ToList();
        }
    }
}
