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
        private const int MaxResultCommentLength = 1000;

        // Teacher: write a few words about one student's result —
        // 1) pick the student, 2) write the comment. The student and the parents receive it.
        private async ValueTask ShowResultsToCommentAsync(TelegramUser user, Guid examId)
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

            Dictionary<Guid, TelegramUser> studentsById =
                await RetrieveUsersByIdAsync(results.Select(result => result.StudentId));

            await SendAsync(
                user,
                BotTexts.ChooseResultToComment(exam.ExamName),
                InlineList(results.Take(MaxListedRows).Select(result => (
                    BotTexts.ResultToCommentLabel(
                        studentName: studentsById.GetValueOrDefault(result.StudentId)?.FullName ?? "—",
                        correctCount: result.CorrectCount,
                        totalQuestions: result.TotalQuestions,
                        hasComment: !string.IsNullOrWhiteSpace(result.TeacherComment)),
                    Callback(CallbackActions.CommentResult, result.ResultId)))));
        }

        private async ValueTask StartCommentingResultAsync(TelegramUser user, Guid resultId)
        {
            (Result result, Exam exam, TelegramUser student) = await RetrieveCommentTargetAsync(user, resultId);

            if (result is null)
            {
                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.WritingResultComment,
                data: resultId.ToString("N"));

            await SendAsync(
                user,
                BotTexts.AskResultComment(student.FullName, exam.ExamName),
                CancelKeyboard());
        }

        private async ValueTask SaveResultCommentAsync(TelegramUser user, string comment)
        {
            if (comment.Length > MaxResultCommentLength)
            {
                await SendAsync(user, BotTexts.ResultCommentTooLong);

                return;
            }

            (Result result, Exam exam, TelegramUser student) =
                Guid.TryParseExact(user.ConversationData, "N", out Guid resultId)
                    ? await RetrieveCommentTargetAsync(user, resultId)
                    : (null, null, null);

            await ResetConversationAsync(user);

            if (result is null)
            {
                return;
            }

            await this.resultProcessingService.SetTeacherCommentAsync(result, comment, user.Id);
            await SendMenuAsync(user, BotTexts.ResultCommentSaved(student.FullName));

            await TryNotifyAsync(student, BotTexts.ResultCommentNotification(
                examName: exam.ExamName,
                comment: comment,
                teacherName: user.FullName));

            await NotifyParentsAsync(student.Id, BotTexts.ChildResultCommentNotification(
                childName: student.FullName,
                examName: exam.ExamName,
                comment: comment,
                teacherName: user.FullName));
        }

        // The result with its exam and student, when the user may comment on it.
        // Otherwise the user is told and all three are null.
        private async ValueTask<(Result, Exam, TelegramUser)> RetrieveCommentTargetAsync(
            TelegramUser user,
            Guid resultId)
        {
            Result result = await this.resultProcessingService.RetrieveResultByIdAsync(resultId);

            if (result is null)
            {
                await SendAsync(user, BotTexts.NotFound);

                return (null, null, null);
            }

            Exam exam = await RetrieveManagedExamAsync(user, result.ExamId);

            if (exam is null)
            {
                return (null, null, null);
            }

            TelegramUser student = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(result.StudentId);

            if (student is null)
            {
                await SendAsync(user, BotTexts.NotFound);

                return (null, null, null);
            }

            return (result, exam, student);
        }
    }
}
