// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Processings.Exams;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int WeeklyReportPeriodDays = 7;
        private const int WeeklyReportMinGapDays = 6;
        private const int MaxWeeklyLinesPerChild = 15;

        // Student: the code their parent uses to link to them
        private async ValueTask ShowParentLinkCodeAsync(TelegramUser student)
        {
            await ResetConversationAsync(student);

            string code = await this.telegramUserProcessingService
                .RetrieveOrCreateParentLinkCodeAsync(student);

            await SendMenuAsync(
                student,
                BotTexts.ParentLinkCode(code, await BuildParentLinkAsync(code)));
        }

        // Parent: link a child with the child's code
        private async ValueTask StartLinkingChildAsync(TelegramUser parent)
        {
            await SetConversationAsync(parent, ConversationState.LinkingChildCode);
            await SendAsync(parent, BotTexts.AskChildCode, CancelKeyboard());
        }

        private async ValueTask LinkChildByCodeAsync(TelegramUser parent, string parentLinkCode)
        {
            TelegramUser child = await this.telegramUserProcessingService
                .RetrieveStudentByParentLinkCodeAsync(parentLinkCode);

            if (child is null)
            {
                await SendAsync(parent, BotTexts.ChildNotFound);

                return;
            }

            bool isLinked = await this.parentStudentRelationshipProcessingService
                .LinkParentToStudentAsync(parent.Id, child.Id);

            await ResetConversationAsync(parent);

            if (!isLinked)
            {
                await SendMenuAsync(parent, BotTexts.ChildAlreadyLinked(child.FullName));

                return;
            }

            await SendMenuAsync(parent, BotTexts.ChildLinked(child.FullName));

            // The student is told, so nobody can follow their results unnoticed
            await TryNotifyAsync(child, BotTexts.ParentLinkedNotification(parent.FullName));
        }

        // Parent: browse children and their results
        private async ValueTask ShowChildrenAsync(TelegramUser parent)
        {
            List<Guid> childIds = await this.parentStudentRelationshipProcessingService
                .RetrieveStudentIdsByParentIdAsync(parent.Id);

            List<TelegramUser> children = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(childIds);

            if (children.Count == 0)
            {
                await SendMenuAsync(parent, BotTexts.NoChildren);

                return;
            }

            // With one child there is nothing to choose
            if (children.Count == 1)
            {
                await ShowChildCardAsync(parent, children[0].Id);

                return;
            }

            await SendAsync(parent, BotTexts.ChooseChild, InlineList(children
                .OrderBy(child => child.FullName)
                .Select(child => (child.FullName, Callback(CallbackActions.Child, child.Id)))));
        }

        // Results, attendance and payments of one child, in one message
        private async ValueTask ShowChildCardAsync(TelegramUser parent, Guid childId)
        {
            bool isParent = await this.parentStudentRelationshipProcessingService
                .IsParentOfStudentAsync(parent.Id, childId);

            TelegramUser child = isParent
                ? await this.telegramUserProcessingService.RetrieveTelegramUserByIdAsync(childId)
                : null;

            if (child is null)
            {
                await SendAsync(parent, BotTexts.NotFound);

                return;
            }

            List<string> lines = await BuildRecentResultLinesAsync(childId);

            string results = lines.Count == 0
                ? BotTexts.ChildNoResults(child.FullName)
                : BotTexts.ChildResults(child.FullName, lines);

            string card = BotTexts.ChildCard(
                results: results,
                attendance: await BuildAttendanceSummaryAsync(childId),
                payments: await BuildPaymentSummaryAsync(childId));

            await SendAsync(parent, card, InlineList(new[]
            {
                (BotTexts.RefreshButton, Callback(CallbackActions.Child, childId))
            }));
        }

        // Sends the same text to every parent linked to the student
        private async ValueTask NotifyParentsAsync(Guid studentId, string text)
        {
            List<ParentStudentRelationship> relationships =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveRelationshipsByStudentIdsAsync(new[] { studentId });

            List<TelegramUser> parents = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(
                    relationships.Select(relationship => relationship.ParentId));

            foreach (TelegramUser parent in parents)
            {
                await TryNotifyAsync(parent, text);
            }
        }

        // When an exam is closed, parents get the final result with rank and mistakes,
        // or a notice that their child did not take the exam.
        private async ValueTask SendExamReportToParentsAsync(Exam exam)
        {
            List<StudentAssignment> assignments = await this.studentAssignmentProcessingService
                .RetrieveStudentAssignmentsByExamIdAsync(exam.ExamId);

            // Ordered from the best result to the worst
            List<Result> results = await this.resultProcessingService
                .RetrieveResultsByExamIdAsync(exam.ExamId);

            List<Guid> studentIds = assignments
                .Select(assignment => assignment.StudentId)
                .Concat(results.Select(result => result.StudentId))
                .Distinct()
                .ToList();

            List<ParentStudentRelationship> relationships =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveRelationshipsByStudentIdsAsync(studentIds);

            if (relationships.Count == 0)
            {
                return;
            }

            List<TelegramUser> people = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(relationships
                    .SelectMany(relationship => new[] { relationship.ParentId, relationship.StudentId }));

            Dictionary<Guid, TelegramUser> peopleById = people.ToDictionary(person => person.Id);

            foreach (ParentStudentRelationship relationship in relationships)
            {
                if (!peopleById.TryGetValue(relationship.ParentId, out TelegramUser parent) ||
                    !peopleById.TryGetValue(relationship.StudentId, out TelegramUser child))
                {
                    continue;
                }

                int resultIndex = results.FindIndex(result => result.StudentId == child.Id);

                if (resultIndex < 0)
                {
                    await TryNotifyAsync(parent, BotTexts.ChildMissedExam(child.FullName, exam.ExamName));

                    continue;
                }

                Result result = results[resultIndex];

                await TryNotifyAsync(parent, BotTexts.ChildExamReport(
                    childName: child.FullName,
                    examName: exam.ExamName,
                    correctCount: result.CorrectCount,
                    totalQuestions: result.TotalQuestions,
                    score: result.ScorePercentage,
                    rank: resultIndex + 1,
                    participantCount: results.Count,
                    wrongQuestionNumbers: AnswerSheet
                        .Score(exam.CorrectAnswers, result.StudentAnswers)
                        .WrongQuestionNumbers));
            }
        }

        public async ValueTask<int> SendWeeklyParentReportsAsync(DateTime utcNow)
        {
            DateTime periodStart = utcNow.AddDays(-WeeklyReportPeriodDays);
            DateTime lastAllowedReport = utcNow.AddDays(-WeeklyReportMinGapDays);

            List<ParentStudentRelationship> relationships =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveAllParentStudentRelationships()
                    .ToListAsync();

            List<TelegramUser> people = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(relationships
                    .SelectMany(relationship => new[] { relationship.ParentId, relationship.StudentId }));

            Dictionary<Guid, TelegramUser> peopleById = people.ToDictionary(person => person.Id);
            var sectionsByChildId = new Dictionary<Guid, string>();
            int sentCount = 0;

            foreach (IGrouping<Guid, ParentStudentRelationship> parentGroup in
                relationships.GroupBy(relationship => relationship.ParentId))
            {
                if (!peopleById.TryGetValue(parentGroup.Key, out TelegramUser parent) ||
                    parent.LastWeeklyReportAt > lastAllowedReport)
                {
                    continue;
                }

                var sections = new List<string>();

                foreach (Guid childId in parentGroup.Select(relationship => relationship.StudentId))
                {
                    if (!peopleById.TryGetValue(childId, out TelegramUser child))
                    {
                        continue;
                    }

                    // Siblings' parents share the same section, so build it once
                    if (!sectionsByChildId.TryGetValue(childId, out string section))
                    {
                        section = await BuildWeeklyChildSectionAsync(child, periodStart, utcNow);
                        sectionsByChildId[childId] = section;
                    }

                    if (section is not null)
                    {
                        sections.Add(section);
                    }
                }

                // Nothing happened this week: no message, and the parent stays due
                if (sections.Count == 0)
                {
                    continue;
                }

                await TryNotifyAsync(parent, BotTexts.WeeklyReport(sections));
                parent.LastWeeklyReportAt = utcNow;
                await this.telegramUserProcessingService.ModifyTelegramUserAsync(parent);
                sentCount++;
            }

            return sentCount;
        }

        // Returns null when the child had no exam activity in the period.
        private async ValueTask<string> BuildWeeklyChildSectionAsync(
            TelegramUser child,
            DateTime periodStart,
            DateTime periodEnd)
        {
            List<Result> results = await this.resultProcessingService
                .RetrieveResultsByStudentIdSinceAsync(child.Id, periodStart);

            List<StudentAssignment> unsubmittedAssignments =
                (await this.studentAssignmentProcessingService
                    .RetrieveStudentAssignmentsByStudentIdAsync(child.Id))
                .Where(assignment => assignment.AttemptsUsed == 0)
                .ToList();

            List<Exam> exams = await this.examProcessingService.RetrieveExamsByIdsAsync(
                results.Select(result => result.ExamId)
                    .Concat(unsubmittedAssignments.Select(assignment => assignment.ExamId)));

            Dictionary<Guid, Exam> examsById = exams.ToDictionary(exam => exam.ExamId);

            // Missed = assigned, never submitted, and the exam was closed during this period
            int missedCount = unsubmittedAssignments.Count(assignment =>
                examsById.TryGetValue(assignment.ExamId, out Exam exam)
                    && exam.ClosedAt >= periodStart
                    && exam.ClosedAt <= periodEnd);

            // Lessons after the previous report's day, up to and including today
            List<Attendance> attendances = await this.attendanceProcessingService
                .RetrieveAttendancesByStudentIdAsync(
                    child.Id,
                    from: BotClock.TashkentDate(periodStart).AddDays(1),
                    to: BotClock.TashkentDate(periodEnd));

            if (results.Count == 0 && missedCount == 0 && attendances.Count == 0)
            {
                return null;
            }

            List<string> resultLines = results
                .Where(result => examsById.ContainsKey(result.ExamId))
                .Take(MaxWeeklyLinesPerChild)
                .Select(result => BotTexts.WeeklyResultLine(
                    examName: examsById[result.ExamId].ExamName,
                    correctCount: result.CorrectCount,
                    totalQuestions: result.TotalQuestions,
                    score: result.ScorePercentage))
                .ToList();

            return BotTexts.WeeklyChildSection(
                childName: child.FullName,
                resultLines: resultLines,
                averageScore: results.Count == 0
                    ? null
                    : results.Average(result => result.ScorePercentage),
                missedCount: missedCount,
                lessonCount: attendances.Count,
                attendedCount: attendances.Count(attendance => attendance.IsPresent));
        }
    }
}
