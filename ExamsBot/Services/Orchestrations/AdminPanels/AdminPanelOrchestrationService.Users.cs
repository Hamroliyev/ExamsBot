// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Groups;
using ExamsBot.Models.Payments;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Processings.Payments;

namespace ExamsBot.Services.Orchestrations.AdminPanels
{
    public partial class AdminPanelOrchestrationService
    {
        private const int MaxUserDetailRows = 20;

        // Everything the center knows about one person, on one page.
        public async ValueTask<UserDetailView> RetrieveUserDetailAsync(Guid userId)
        {
            TelegramUser user = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(userId);

            if (user is null)
            {
                return null;
            }

            DateTime today = BotClock.TashkentToday();
            DateTime month = BotClock.MonthStart(today);

            // As a student
            List<Group> studyGroups = await this.groupProcessingService
                .RetrieveGroupsByStudentIdAsync(userId);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByStudentIdAsync(userId);

            List<Result> results = await this.resultProcessingService
                .RetrieveRecentResultsByStudentIdAsync(userId, MaxUserDetailRows);

            List<Exam> exams = await this.examProcessingService
                .RetrieveExamsByIdsAsync(results.Select(result => result.ExamId));

            Dictionary<Guid, Exam> examsById = exams.ToDictionary(exam => exam.ExamId);

            List<Attendance> attendances = await this.attendanceProcessingService
                .RetrieveAttendancesByStudentIdAsync(userId, month, today);

            // As a teacher
            List<Group> taughtGroups = await this.groupProcessingService
                .RetrieveGroupsByTeacherIdAsync(userId);

            // Family
            List<ParentStudentRelationship> parentLinks =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveRelationshipsByStudentIdsAsync(new[] { userId });

            List<Guid> childIds = await this.parentStudentRelationshipProcessingService
                .RetrieveStudentIdsByParentIdAsync(userId);

            List<Appeal> appeals = await this.appealProcessingService
                .RetrieveRecentAppealsByAuthorIdAsync(userId, MaxUserDetailRows);

            Dictionary<Guid, string> groupNamesById = await RetrieveGroupNamesByIdAsync();

            Dictionary<Guid, TelegramUser> peopleById = await RetrieveUsersByIdAsync(
                parentLinks.Select(link => link.ParentId)
                    .Concat(childIds)
                    .Concat(studyGroups.Select(group => group.TeacherId))
                    .Concat(payments.Select(payment => payment.RecordedById))
                    .Concat(appeals.SelectMany(PeopleOf)));

            return new UserDetailView
            {
                User = MapUser(user),
                Month = month,

                StudyGroups = studyGroups
                    .Select(group =>
                    {
                        decimal paid = payments
                            .Where(payment => payment.GroupId == group.GroupId && payment.PeriodMonth == month)
                            .Sum(payment => payment.Amount);

                        return new UserGroupRow
                        {
                            GroupId = group.GroupId,
                            Name = group.Name,
                            TeacherName = peopleById.GetValueOrDefault(group.TeacherId)?.FullName ?? "—",
                            MonthlyFee = group.MonthlyFee,
                            Paid = paid,
                            Debt = PaymentLedger.Debt(group.MonthlyFee, paid)
                        };
                    })
                    .ToList(),

                TaughtGroups = taughtGroups
                    .Select(group => new UserGroupRow
                    {
                        GroupId = group.GroupId,
                        Name = group.Name,
                        MonthlyFee = group.MonthlyFee
                    })
                    .ToList(),

                Results = results
                    .Where(result => examsById.ContainsKey(result.ExamId))
                    .Select(result => new UserResultRow
                    {
                        ExamId = result.ExamId,
                        ExamName = examsById[result.ExamId].ExamName,
                        CorrectCount = result.CorrectCount,
                        TotalQuestions = result.TotalQuestions,
                        ScorePercentage = result.ScorePercentage,
                        SubmittedAt = result.SubmittedAt
                    })
                    .ToList(),

                LessonCount = attendances.Count,
                PresentCount = attendances.Count(attendance => attendance.IsPresent),

                AbsentDates = attendances
                    .Where(attendance => !attendance.IsPresent)
                    .Select(attendance => attendance.LessonDate)
                    .ToList(),

                Payments = payments
                    .Take(MaxUserDetailRows)
                    .Select(payment => new PaymentRow
                    {
                        PaymentId = payment.PaymentId,
                        StudentName = user.FullName,
                        GroupName = groupNamesById.GetValueOrDefault(payment.GroupId, "—"),
                        Amount = payment.Amount,
                        PeriodMonth = payment.PeriodMonth,
                        RecordedByName = peopleById.GetValueOrDefault(payment.RecordedById)?.FullName ?? "—",
                        CreatedAt = payment.CreatedAt
                    })
                    .ToList(),

                Parents = parentLinks
                    .Where(link => peopleById.ContainsKey(link.ParentId))
                    .Select(link => MapUser(peopleById[link.ParentId]))
                    .ToList(),

                Children = childIds
                    .Where(peopleById.ContainsKey)
                    .Select(childId => MapUser(peopleById[childId]))
                    .ToList(),

                Appeals = appeals.Select(appeal => MapAppeal(appeal, peopleById)).ToList()
            };
        }

        private static UserRow MapUser(TelegramUser user)
        {
            return new UserRow
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                IsFullyRegistered = user.IsFullyRegistered,
                RegisteredAt = user.RegisteredAt
            };
        }
    }
}
