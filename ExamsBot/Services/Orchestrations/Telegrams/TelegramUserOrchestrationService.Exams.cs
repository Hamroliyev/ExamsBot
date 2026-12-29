// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Groups;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Processings.Exams;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxExamNameLength = 200;
        private const char ConversationDataSeparator = '\n';

        // Teacher: create an exam — 1) name, 2) answer key, 3) group
        private async ValueTask StartExamCreationAsync(TelegramUser user)
        {
            await SetConversationAsync(user, ConversationState.CreatingExamName);
            await SendAsync(user, BotTexts.AskExamName, CancelKeyboard());
        }

        private async ValueTask ReceiveExamNameAsync(TelegramUser user, string examName)
        {
            if (examName.Length > MaxExamNameLength)
            {
                await SendAsync(user, BotTexts.ExamNameTooLong);

                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.CreatingExamAnswerKey,
                data: SingleLine(examName));

            await SendAsync(user, BotTexts.AskAnswerKey);
        }

        private async ValueTask ReceiveExamAnswerKeyAsync(TelegramUser user, string text)
        {
            AnswerSheetError error = AnswerSheet.TryParseKey(text, out string answerKey);

            if (error != AnswerSheetError.None)
            {
                await SendAsync(user, BotTexts.AnswerSheetErrorText(error));

                return;
            }

            string examName = user.ConversationData;

            List<Group> groups = await this.groupProcessingService
                .RetrieveGroupsByTeacherIdAsync(user.Id);

            if (groups.Count == 0)
            {
                await FinishExamCreationAsync(user, examName, answerKey, group: null);

                return;
            }

            await SetConversationAsync(
                user,
                ConversationState.CreatingExamGroup,
                data: $"{examName}{ConversationDataSeparator}{answerKey}");

            IEnumerable<(string, string)> buttons = groups
                .Select(group => (group.Name, Callback(CallbackActions.SelectExamGroup, group.GroupId)))
                .Append((BotTexts.NoGroupButton,
                    $"{CallbackActions.SelectExamGroup}:{CallbackActions.NoGroup}"));

            await SendAsync(user, BotTexts.AskExamGroup, InlineList(buttons));
        }

        private async ValueTask CreateExamForSelectedGroupAsync(TelegramUser user, string argument)
        {
            string[] data = (user.ConversationData ?? string.Empty)
                .Split(ConversationDataSeparator, 2);

            // An old button pressed after the conversation is over
            if (user.ConversationState != ConversationState.CreatingExamGroup || data.Length != 2)
            {
                return;
            }

            Group group = null;

            if (argument != CallbackActions.NoGroup)
            {
                if (Guid.TryParseExact(argument, "N", out Guid groupId))
                {
                    group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);
                }

                if (group is null || !CanManage(user, group.TeacherId))
                {
                    await SendAsync(user, BotTexts.NotFound);

                    return;
                }
            }

            await FinishExamCreationAsync(user, examName: data[0], answerKey: data[1], group);
        }

        private async ValueTask FinishExamCreationAsync(
            TelegramUser user,
            string examName,
            string answerKey,
            Group group)
        {
            Exam exam = await this.examProcessingService
                .CreateExamAsync(user.Id, examName, answerKey, group?.GroupId);

            var students = new List<TelegramUser>();

            if (group is not null)
            {
                List<Guid> studentIds = await this.groupProcessingService
                    .RetrieveStudentIdsByGroupIdAsync(group.GroupId);

                await this.studentAssignmentProcessingService
                    .AssignExamToStudentsAsync(exam, studentIds);

                students = await this.telegramUserProcessingService
                    .RetrieveTelegramUsersByIdsAsync(studentIds);
            }

            await ResetConversationAsync(user);

            string card = BotTexts.ExamCard(
                name: exam.ExamName,
                testKey: exam.TestKey,
                questionCount: exam.QuestionCount,
                examLink: await BuildExamLinkAsync(exam.TestKey),
                deadlineUtc: exam.Deadline,
                isOpen: true,
                groupName: group?.Name,
                submittedCount: 0,
                assignedCount: students.Count,
                averageScore: null);

            await SendMenuAsync(user, BotTexts.ExamCreated(card));

            foreach (TelegramUser student in students)
            {
                // The button starts the submission at once: no menu, no code to type
                await TryNotifyAsync(
                    student,
                    BotTexts.NewExamNotification(
                        name: exam.ExamName,
                        groupName: group.Name,
                        questionCount: exam.QuestionCount),
                    InlineList(new[]
                    {
                        (BotTexts.SubmitAnswersButton,
                            Callback(CallbackActions.SubmitExam, exam.ExamId))
                    }));
            }
        }

        // Teacher: browse exams
        private async ValueTask ShowExamsAsync(TelegramUser user)
        {
            List<Exam> exams = await this.examProcessingService
                .RetrieveRecentExamsByTeacherIdAsync(user.Id, ListSize);

            if (exams.Count == 0)
            {
                await SendMenuAsync(user, BotTexts.NoExams);

                return;
            }

            await SendAsync(user, BotTexts.ChooseExam, InlineList(exams.Select(exam =>
            {
                string status = this.examProcessingService.IsOpen(exam) ? "✅" : "🔒";

                return ($"{status} {exam.ExamName}", Callback(CallbackActions.Exam, exam.ExamId));
            })));
        }

        private async ValueTask ShowExamCardAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await RetrieveManagedExamAsync(user, examId);

            if (exam is null)
            {
                return;
            }

            List<Result> results = await this.resultProcessingService
                .RetrieveResultsByExamIdAsync(examId);

            int assignedCount = await this.studentAssignmentProcessingService
                .CountStudentAssignmentsByExamIdAsync(examId);

            Group group = exam.GroupId is null
                ? null
                : await this.groupProcessingService.RetrieveGroupByIdAsync(exam.GroupId.Value);

            bool isOpen = this.examProcessingService.IsOpen(exam);

            string card = BotTexts.ExamCard(
                name: exam.ExamName,
                testKey: exam.TestKey,
                questionCount: exam.QuestionCount,
                examLink: isOpen ? await BuildExamLinkAsync(exam.TestKey) : null,
                deadlineUtc: exam.Deadline,
                isOpen: isOpen,
                groupName: group?.Name,
                submittedCount: results.Count,
                assignedCount: Math.Max(assignedCount, results.Count),
                averageScore: results.Count == 0
                    ? null
                    : results.Average(result => result.ScorePercentage));

            var buttons = new List<(string, string)>
            {
                (BotTexts.ExamResultsButton, Callback(CallbackActions.ExamResults, examId)),
                (BotTexts.NonSubmittersButton, Callback(CallbackActions.ExamNonSubmitters, examId)),
                (BotTexts.QuestionAnalysisButton, Callback(CallbackActions.ExamQuestionAnalysis, examId)),
                (BotTexts.CommentResultButton, Callback(CallbackActions.ResultsToComment, examId))
            };

            if (isOpen)
            {
                buttons.Add((BotTexts.ExamDeadlineButton, Callback(CallbackActions.ExamDeadline, examId)));
                buttons.Add((BotTexts.CloseExamButton, Callback(CallbackActions.CloseExam, examId)));
            }

            await SendAsync(user, card, InlineList(buttons));
        }

        private async ValueTask ShowExamResultsAsync(TelegramUser user, Guid examId)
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

            List<TelegramUser> students = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(results.Select(result => result.StudentId));

            Dictionary<Guid, string> namesById =
                students.ToDictionary(student => student.Id, student => student.FullName);

            List<string> lines = results
                .Take(MaxListedRows)
                .Select(result => BotTexts.ResultLine(
                    studentName: namesById.GetValueOrDefault(result.StudentId, "—"),
                    correctCount: result.CorrectCount,
                    totalQuestions: result.TotalQuestions,
                    score: result.ScorePercentage))
                .ToList();

            await SendAsync(user, BotTexts.ExamResults(exam.ExamName, lines));
        }

        private async ValueTask CloseExamAsync(TelegramUser user, Guid examId)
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

            Exam closedExam = await this.examProcessingService.CloseExamAsync(examId);
            await SendAsync(user, BotTexts.ExamClosed);
            await SendExamReportToParentsAsync(closedExam);
        }

        // Returns the exam only when the user may manage it; otherwise tells them and returns null.
        private async ValueTask<Exam> RetrieveManagedExamAsync(TelegramUser user, Guid examId)
        {
            Exam exam = await this.examProcessingService.RetrieveExamByIdAsync(examId);

            if (exam is null || !CanManage(user, exam.CreatedByTeacherId))
            {
                await SendAsync(user, BotTexts.NotFound);

                return null;
            }

            return exam;
        }
    }
}
