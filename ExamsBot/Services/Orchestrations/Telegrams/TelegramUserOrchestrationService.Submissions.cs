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
        // Student: submit answers — 1) test code, 2) answers
        private async ValueTask StartSubmissionAsync(TelegramUser user)
        {
            await SetConversationAsync(user, ConversationState.SubmittingExamCode);
            await SendAsync(user, BotTexts.AskExamCode, CancelKeyboard());
        }

        private async ValueTask ReceiveExamCodeAsync(TelegramUser user, string testKey)
        {
            Exam exam = await this.examProcessingService.RetrieveOpenExamByTestKeyAsync(testKey);

            if (exam is null)
            {
                await SendAsync(user, BotTexts.ExamNotFound);

                return;
            }

            await BeginSubmissionAsync(user, exam);
        }

        // From the button under the "new exam" notice: there is no code to type
        private async ValueTask StartSubmissionForExamAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await this.examProcessingService.RetrieveExamByIdAsync(examId);

            if (exam is null || !this.examProcessingService.IsOpen(exam))
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.ExamNoLongerOpen);

                return;
            }

            await BeginSubmissionAsync(user, exam);
        }

        private async ValueTask BeginSubmissionAsync(TelegramUser user, Exam exam)
        {
            Result existingResult = await this.resultProcessingService
                .RetrieveResultAsync(user.Id, exam.ExamId);

            if (existingResult is not null && existingResult.AttemptsCount >= exam.MaxAttemptsAllowed)
            {
                await ResetConversationAsync(user);

                await SendMenuAsync(user, BotTexts.AlreadySubmitted(
                    examName: exam.ExamName,
                    correctCount: existingResult.CorrectCount,
                    totalQuestions: existingResult.TotalQuestions,
                    score: existingResult.ScorePercentage));

                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.SubmittingAnswers,
                data: exam.ExamId.ToString("N"));

            await SendAsync(
                user,
                BotTexts.AskAnswers(exam.ExamName, exam.QuestionCount),
                CancelKeyboard());
        }

        // The answers are not graded yet: the student first sees them laid out by question
        // and confirms, because an exam can be submitted only once.
        private async ValueTask ReceiveAnswersAsync(TelegramUser user, string text)
        {
            Exam exam = await RetrieveExamBeingSubmittedAsync(user);

            if (exam is null)
            {
                return;
            }

            AnswerSheetError error =
                AnswerSheet.TryParseSubmission(text, exam.QuestionCount, out string answers);

            if (error != AnswerSheetError.None)
            {
                await SendAsync(user, BotTexts.AnswerSheetErrorText(error, exam.QuestionCount));

                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.ConfirmingAnswers,
                data: $"{exam.ExamId:N}{DataSeparator}{answers}");

            await SendAsync(user, BotTexts.AnswersPreview(exam.ExamName, answers), InlineList(new[]
            {
                (BotTexts.ConfirmAnswersButton,
                    $"{CallbackActions.ConfirmAnswers}:{CallbackActions.Confirm}"),

                (BotTexts.EditAnswersButton,
                    $"{CallbackActions.ConfirmAnswers}:{CallbackActions.Edit}")
            }));
        }

        private async ValueTask HandleAnswerConfirmationAsync(TelegramUser user, string argument)
        {
            // A button of a preview that was already confirmed or replaced
            if (user.ConversationState != ConversationState.ConfirmingAnswers)
            {
                await SendAsync(user, BotTexts.AnswersPreviewExpired);

                return;
            }

            if (argument == CallbackActions.Confirm)
            {
                await ConfirmAnswersAsync(user);

                return;
            }

            Exam exam = await RetrieveExamBeingSubmittedAsync(user);

            if (exam is null)
            {
                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.SubmittingAnswers,
                data: exam.ExamId.ToString("N"));

            await SendAsync(
                user,
                BotTexts.AskAnswers(exam.ExamName, exam.QuestionCount),
                CancelKeyboard());
        }

        // The open exam of the submission in progress. When there is none any more,
        // the submission is ended, the student is told, and null is returned.
        private async ValueTask<Exam> RetrieveExamBeingSubmittedAsync(TelegramUser user)
        {
            string examIdText = (user.ConversationData ?? string.Empty).Split(DataSeparator)[0];

            Exam exam = Guid.TryParseExact(examIdText, "N", out Guid examId)
                ? await this.examProcessingService.RetrieveExamByIdAsync(examId)
                : null;

            if (exam is null || !this.examProcessingService.IsOpen(exam))
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.ExamNoLongerOpen);

                return null;
            }

            return exam;
        }

        private async ValueTask ConfirmAnswersAsync(TelegramUser user)
        {
            Exam exam = await RetrieveExamBeingSubmittedAsync(user);

            if (exam is null)
            {
                return;
            }

            string answers = user.ConversationData.Split(DataSeparator).ElementAtOrDefault(1);

            if (answers is null || answers.Length != exam.QuestionCount)
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.AnswersPreviewExpired);

                return;
            }

            StudentAssignment assignment = await this.studentAssignmentProcessingService
                .RetrieveOrAddStudentAssignmentAsync(exam, user.Id);

            if (assignment.AttemptsUsed >= assignment.MaxAttemptsAllowed)
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.ExamNoLongerOpen);

                return;
            }

            Result result = await this.resultProcessingService
                .SubmitAnswersAsync(exam, assignment, answers);

            await this.studentAssignmentProcessingService
                .MarkStudentAssignmentAsGradedAsync(assignment);

            await ResetConversationAsync(user);

            await SendMenuAsync(user, BotTexts.SubmissionAccepted(
                examName: exam.ExamName,
                correctCount: result.CorrectCount,
                totalQuestions: result.TotalQuestions,
                score: result.ScorePercentage));

            TelegramUser teacher = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(exam.CreatedByTeacherId);

            if (teacher is not null)
            {
                await TryNotifyAsync(teacher, BotTexts.SubmissionReceived(
                    studentName: user.FullName,
                    examName: exam.ExamName,
                    correctCount: result.CorrectCount,
                    totalQuestions: result.TotalQuestions,
                    score: result.ScorePercentage));
            }

            await NotifyParentsAsync(user.Id, BotTexts.ChildSubmitted(
                childName: user.FullName,
                examName: exam.ExamName,
                correctCount: result.CorrectCount,
                totalQuestions: result.TotalQuestions,
                score: result.ScorePercentage));
        }

        // Student: recent results. Mistakes are revealed only after the exam is closed,
        // so an open exam's answer key cannot be worked out from them.
        private async ValueTask ShowMyResultsAsync(TelegramUser user)
        {
            List<string> lines = await BuildRecentResultLinesAsync(user.Id);

            if (lines.Count == 0)
            {
                await SendMenuAsync(user, BotTexts.NoMyResults);

                return;
            }

            await SendMenuAsync(user, BotTexts.MyResults(lines));
        }

        private async ValueTask<List<string>> BuildRecentResultLinesAsync(Guid studentId)
        {
            List<Result> results = await this.resultProcessingService
                .RetrieveRecentResultsByStudentIdAsync(studentId, ListSize);

            List<Exam> exams = await this.examProcessingService
                .RetrieveExamsByIdsAsync(results.Select(result => result.ExamId));

            Dictionary<Guid, Exam> examsById = exams.ToDictionary(exam => exam.ExamId);
            var lines = new List<string>();

            foreach (Result result in results)
            {
                if (!examsById.TryGetValue(result.ExamId, out Exam exam))
                {
                    continue;
                }

                List<int> wrongQuestionNumbers = this.examProcessingService.IsOpen(exam)
                    ? null
                    : AnswerSheet.Score(exam.CorrectAnswers, result.StudentAnswers).WrongQuestionNumbers;

                lines.Add(BotTexts.MyResultLine(
                    examName: exam.ExamName,
                    correctCount: result.CorrectCount,
                    totalQuestions: result.TotalQuestions,
                    score: result.ScorePercentage,
                    wrongQuestionNumbers: wrongQuestionNumbers,
                    teacherComment: result.TeacherComment));
            }

            return lines;
        }
    }
}
