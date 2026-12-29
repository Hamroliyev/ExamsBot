// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Payments;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.Telegrams;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Processings.Appeals;
using ExamsBot.Services.Processings.Attendances;
using ExamsBot.Services.Processings.CenterSettings;
using ExamsBot.Services.Processings.Exams;
using ExamsBot.Services.Processings.Groups;
using ExamsBot.Services.Processings.Leads;
using ExamsBot.Services.Processings.ParentStudentRelationships;
using ExamsBot.Services.Processings.Payments;
using ExamsBot.Services.Processings.Results;
using ExamsBot.Services.Processings.Telegrams;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Orchestrations.AdminPanels
{
    public partial class AdminPanelOrchestrationService : IAdminPanelOrchestrationService
    {
        private const int MaxAppealTextLength = 2000;
        private const int MaxListedAppeals = 200;
        private const int MaxListedExams = 200;
        private const int MaxListedLeads = 500;
        private const int MaxLeadNameLength = 200;
        private const int MaxLeadPhoneLength = 30;
        private const int MaxLeadInterestLength = 500;
        private const int MaxLeadNoteLength = 1000;
        private const int MaxSettingLength = 1000;

        private readonly ITelegramService telegramService;
        private readonly ITelegramUserProcessingService telegramUserProcessingService;
        private readonly IGroupProcessingService groupProcessingService;
        private readonly IExamProcessingService examProcessingService;
        private readonly IResultProcessingService resultProcessingService;
        private readonly IAttendanceProcessingService attendanceProcessingService;
        private readonly IPaymentProcessingService paymentProcessingService;
        private readonly IAppealProcessingService appealProcessingService;
        private readonly ILeadProcessingService leadProcessingService;
        private readonly ICenterSettingProcessingService centerSettingProcessingService;

        private readonly IParentStudentRelationshipProcessingService
            parentStudentRelationshipProcessingService;

        private readonly ILoggingBroker loggingBroker;

        public AdminPanelOrchestrationService(
            ITelegramService telegramService,
            ITelegramUserProcessingService telegramUserProcessingService,
            IGroupProcessingService groupProcessingService,
            IExamProcessingService examProcessingService,
            IResultProcessingService resultProcessingService,
            IAttendanceProcessingService attendanceProcessingService,
            IPaymentProcessingService paymentProcessingService,
            IAppealProcessingService appealProcessingService,
            ILeadProcessingService leadProcessingService,
            ICenterSettingProcessingService centerSettingProcessingService,
            IParentStudentRelationshipProcessingService parentStudentRelationshipProcessingService,
            ILoggingBroker loggingBroker)
        {
            this.telegramService = telegramService;
            this.telegramUserProcessingService = telegramUserProcessingService;
            this.groupProcessingService = groupProcessingService;
            this.examProcessingService = examProcessingService;
            this.resultProcessingService = resultProcessingService;
            this.attendanceProcessingService = attendanceProcessingService;
            this.paymentProcessingService = paymentProcessingService;
            this.appealProcessingService = appealProcessingService;
            this.leadProcessingService = leadProcessingService;
            this.centerSettingProcessingService = centerSettingProcessingService;

            this.parentStudentRelationshipProcessingService =
                parentStudentRelationshipProcessingService;

            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<TelegramUser> RetrieveAdminAsync(Guid userId)
        {
            TelegramUser user = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(userId);

            return user is not null && user.IsFullyRegistered && user.Role == TelegramUserRole.Admin
                ? user
                : null;
        }

        public async ValueTask<DashboardView> RetrieveDashboardAsync()
        {
            IQueryable<TelegramUser> registeredUsers = this.telegramUserProcessingService
                .RetrieveAllTelegramUsers()
                .Where(user => user.IsFullyRegistered);

            List<Exam> exams = await this.examProcessingService.RetrieveAllExams().ToListAsync();
            DateTime month = BotClock.CurrentMonth();
            List<PaymentLedgerRow> ledger = await BuildLedgerAsync(month);

            return new DashboardView
            {
                StudentCount = await registeredUsers.CountAsync(user => user.Role == TelegramUserRole.Student),
                TeacherCount = await registeredUsers.CountAsync(user => user.Role == TelegramUserRole.Teacher),
                ParentCount = await registeredUsers.CountAsync(user => user.Role == TelegramUserRole.Parent),
                GroupCount = (await this.groupProcessingService.RetrieveAllActiveGroupsAsync()).Count,
                ExamCount = exams.Count,
                OpenExamCount = exams.Count(this.examProcessingService.IsOpen),
                ResultCount = await this.resultProcessingService.RetrieveAllResults().CountAsync(),

                OpenAppealCount = await this.appealProcessingService.RetrieveAllAppeals()
                    .CountAsync(appeal => appeal.Status == AppealStatus.Open),

                NewLeadCount = await this.leadProcessingService.RetrieveAllLeads()
                    .CountAsync(lead => lead.Status == LeadStatus.New),

                Month = month,
                Expected = ledger.Sum(row => row.Group.MonthlyFee),
                Collected = ledger.Sum(row => row.Paid),
                Debt = ledger.Sum(row => row.Debt),
                DebtorCount = ledger.Count(row => row.Debt > 0)
            };
        }

        // ------------------------------------------------------------------ users

        public async ValueTask<List<UserRow>> RetrieveUsersAsync(string search, TelegramUserRole? role)
        {
            List<TelegramUser> users = await this.telegramUserProcessingService
                .RetrieveAllTelegramUsers()
                .ToListAsync();

            string term = (search ?? string.Empty).Trim();

            return users
                .Where(user => role is null || user.Role == role)
                .Where(user => term.Length == 0 || MatchesSearch(user, term))
                .OrderBy(user => user.FullName)
                .Select(user => new UserRow
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Username = user.Username,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    IsFullyRegistered = user.IsFullyRegistered,
                    RegisteredAt = user.RegisteredAt
                })
                .ToList();
        }

        // Admins come from configuration, so the panel neither makes nor unmakes them.
        public async ValueTask<bool> ChangeUserRoleAsync(Guid userId, TelegramUserRole role)
        {
            TelegramUser user = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(userId);

            bool isAllowed = user is not null
                && user.IsFullyRegistered
                && user.Role != TelegramUserRole.Admin
                && role != TelegramUserRole.Admin
                && Enum.IsDefined(role);

            if (!isAllowed)
            {
                return false;
            }

            if (user.Role == role)
            {
                return true;
            }

            user.Role = role;
            user.ConversationState = ConversationState.None;
            user.ConversationData = null;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
            await TryNotifyAsync(user, BotTexts.RoleChanged(role));

            return true;
        }

        // ------------------------------------------------------------------ groups

        public async ValueTask<List<GroupRow>> RetrieveGroupsAsync()
        {
            List<Group> groups = await this.groupProcessingService.RetrieveAllActiveGroupsAsync();
            List<GroupStudent> memberships = await this.groupProcessingService.RetrieveAllMembershipsAsync();

            Dictionary<Guid, TelegramUser> teachersById =
                await RetrieveUsersByIdAsync(groups.Select(group => group.TeacherId));

            return groups
                .Select(group => MapGroup(
                    group,
                    teachersById,
                    studentCount: memberships.Count(membership => membership.GroupId == group.GroupId)))
                .ToList();
        }

        public async ValueTask<GroupDetailView> RetrieveGroupDetailAsync(Guid groupId, DateTime month)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null)
            {
                return null;
            }

            DateTime monthStart = BotClock.MonthStart(month);
            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

            List<Guid> studentIds = await this.groupProcessingService
                .RetrieveStudentIdsByGroupIdAsync(groupId);

            Dictionary<Guid, TelegramUser> peopleById =
                await RetrieveUsersByIdAsync(studentIds.Append(group.TeacherId));

            List<Attendance> attendances = await this.attendanceProcessingService
                .RetrieveAttendancesByGroupIdAsync(groupId, monthStart, monthEnd);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(monthStart);

            List<GroupStudentRow> students = studentIds
                .Where(peopleById.ContainsKey)
                .Select(studentId => peopleById[studentId])
                .OrderBy(student => student.FullName)
                .Select(student =>
                {
                    decimal paid = PaymentLedger.PaidAmount(payments, groupId, student.Id);

                    return new GroupStudentRow
                    {
                        StudentId = student.Id,
                        FullName = student.FullName,
                        PhoneNumber = student.PhoneNumber,
                        Paid = paid,
                        Debt = PaymentLedger.Debt(group.MonthlyFee, paid),

                        Attendance = attendances
                            .Where(attendance => attendance.StudentId == student.Id)
                            .ToDictionary(
                                attendance => attendance.LessonDate,
                                attendance => attendance.IsPresent)
                    };
                })
                .ToList();

            return new GroupDetailView
            {
                Group = MapGroup(group, peopleById, studentCount: students.Count),
                Month = monthStart,
                Students = students,

                LessonDates = attendances
                    .Select(attendance => attendance.LessonDate)
                    .Distinct()
                    .OrderBy(date => date)
                    .ToList()
            };
        }

        public async ValueTask<bool> SetGroupFeeAsync(Guid groupId, decimal monthlyFee)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null || monthlyFee < 0)
            {
                return false;
            }

            await this.groupProcessingService.SetMonthlyFeeAsync(group, monthlyFee);

            return true;
        }

        // ------------------------------------------------------------------ exams

        public async ValueTask<List<ExamRow>> RetrieveExamsAsync()
        {
            List<Exam> exams = await this.examProcessingService.RetrieveAllExams()
                .OrderByDescending(exam => exam.CreatedDate)
                .Take(MaxListedExams)
                .ToListAsync();

            List<Result> results = await this.resultProcessingService.RetrieveAllResults().ToListAsync();
            Dictionary<Guid, string> groupNamesById = await RetrieveGroupNamesByIdAsync();

            Dictionary<Guid, TelegramUser> teachersById =
                await RetrieveUsersByIdAsync(exams.Select(exam => exam.CreatedByTeacherId));

            return exams
                .Select(exam => MapExam(
                    exam,
                    teachersById,
                    groupNamesById,
                    results.Where(result => result.ExamId == exam.ExamId).ToList()))
                .ToList();
        }

        public async ValueTask<ExamDetailView> RetrieveExamDetailAsync(Guid examId)
        {
            Exam exam = await this.examProcessingService.RetrieveExamByIdAsync(examId);

            if (exam is null)
            {
                return null;
            }

            // Ordered from the best result to the worst
            List<Result> results = await this.resultProcessingService
                .RetrieveResultsByExamIdAsync(examId);

            Dictionary<Guid, TelegramUser> peopleById = await RetrieveUsersByIdAsync(
                results.Select(result => result.StudentId).Append(exam.CreatedByTeacherId));

            return new ExamDetailView
            {
                Exam = MapExam(exam, peopleById, await RetrieveGroupNamesByIdAsync(), results),
                CorrectAnswers = exam.CorrectAnswers,

                Results = results
                    .Select((result, index) => new ExamResultRow
                    {
                        Rank = index + 1,
                        StudentId = result.StudentId,
                        StudentName = peopleById.GetValueOrDefault(result.StudentId)?.FullName ?? "—",
                        PhoneNumber = peopleById.GetValueOrDefault(result.StudentId)?.PhoneNumber,
                        CorrectCount = result.CorrectCount,
                        TotalQuestions = result.TotalQuestions,
                        ScorePercentage = result.ScorePercentage,
                        SubmittedAt = result.SubmittedAt,

                        WrongQuestionNumbers = AnswerSheet
                            .Score(exam.CorrectAnswers, result.StudentAnswers)
                            .WrongQuestionNumbers
                    })
                    .ToList()
            };
        }

        // ------------------------------------------------------------------ payments

        public async ValueTask<PaymentsView> RetrievePaymentsAsync(DateTime month)
        {
            DateTime monthStart = BotClock.MonthStart(month);
            List<PaymentLedgerRow> ledger = await BuildLedgerAsync(monthStart);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(monthStart);

            Dictionary<Guid, TelegramUser> peopleById = await RetrieveUsersByIdAsync(payments
                .SelectMany(payment => new[] { payment.StudentId, payment.RecordedById }));

            Dictionary<Guid, string> groupNamesById = await RetrieveGroupNamesByIdAsync();

            return new PaymentsView
            {
                Month = monthStart,
                Ledger = ledger,
                Expected = ledger.Sum(row => row.Group.MonthlyFee),
                Collected = payments.Sum(payment => payment.Amount),
                Debt = ledger.Sum(row => row.Debt),

                Payments = payments
                    .OrderByDescending(payment => payment.CreatedAt)
                    .Select(payment => new PaymentRow
                    {
                        PaymentId = payment.PaymentId,
                        StudentName = peopleById.GetValueOrDefault(payment.StudentId)?.FullName ?? "—",
                        GroupName = groupNamesById.GetValueOrDefault(payment.GroupId, "—"),
                        Amount = payment.Amount,
                        PeriodMonth = payment.PeriodMonth,
                        RecordedByName = peopleById.GetValueOrDefault(payment.RecordedById)?.FullName ?? "—",
                        CreatedAt = payment.CreatedAt
                    })
                    .ToList()
            };
        }

        public async ValueTask<bool> RecordPaymentAsync(
            Guid adminId,
            Guid groupId,
            Guid studentId,
            DateTime month,
            decimal amount)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            TelegramUser student = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(studentId);

            if (group is null || student is null || amount <= 0)
            {
                return false;
            }

            DateTime monthStart = BotClock.MonthStart(month);

            await this.paymentProcessingService
                .AddPaymentAsync(studentId, groupId, amount, monthStart, adminId);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(monthStart);

            decimal remainingDebt = PaymentLedger.Debt(
                group.MonthlyFee,
                PaymentLedger.PaidAmount(payments, groupId, studentId));

            // The same notices the bot sends when a payment is recorded in the chat
            await TryNotifyAsync(student, BotTexts.PaymentReceivedNotification(
                groupName: group.Name,
                month: monthStart,
                amount: amount,
                remainingDebt: remainingDebt));

            foreach (TelegramUser parent in await RetrieveParentsAsync(studentId))
            {
                await TryNotifyAsync(parent, BotTexts.ChildPaymentReceivedNotification(
                    childName: student.FullName,
                    groupName: group.Name,
                    month: monthStart,
                    amount: amount,
                    remainingDebt: remainingDebt));
            }

            return true;
        }

        public async ValueTask<bool> RemovePaymentAsync(Guid paymentId) =>
            await this.paymentProcessingService.RemovePaymentAsync(paymentId);

        // ------------------------------------------------------------------ appeals

        public async ValueTask<List<AppealRow>> RetrieveAppealsAsync(AppealStatus? status)
        {
            IQueryable<Appeal> appeals = this.appealProcessingService.RetrieveAllAppeals();

            if (status is not null)
            {
                appeals = appeals.Where(appeal => appeal.Status == status);
            }

            List<Appeal> listed = await appeals
                .OrderByDescending(appeal => appeal.Number)
                .Take(MaxListedAppeals)
                .ToListAsync();

            Dictionary<Guid, TelegramUser> peopleById =
                await RetrieveUsersByIdAsync(listed.SelectMany(PeopleOf));

            return listed.Select(appeal => MapAppeal(appeal, peopleById)).ToList();
        }

        public async ValueTask<AppealRow> RetrieveAppealAsync(Guid appealId)
        {
            Appeal appeal = await this.appealProcessingService.RetrieveAppealByIdAsync(appealId);

            return appeal is null
                ? null
                : MapAppeal(appeal, await RetrieveUsersByIdAsync(PeopleOf(appeal)));
        }

        public async ValueTask<bool> AnswerAppealAsync(Guid adminId, Guid appealId, string answerText)
        {
            string answer = (answerText ?? string.Empty).Trim();
            Appeal appeal = await this.appealProcessingService.RetrieveAppealByIdAsync(appealId);
            TelegramUser admin = await RetrieveAdminAsync(adminId);

            bool isAllowed = appeal is not null
                && admin is not null
                && appeal.Status == AppealStatus.Open
                && answer.Length > 0
                && answer.Length <= MaxAppealTextLength;

            if (!isAllowed)
            {
                return false;
            }

            await this.appealProcessingService.AnswerAppealAsync(appeal, adminId, answer);

            TelegramUser author = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(appeal.AuthorId);

            if (author is not null)
            {
                await TryNotifyAsync(author, BotTexts.AppealAnswerNotification(
                    number: appeal.Number,
                    text: appeal.Text,
                    answerText: answer,
                    answeredByName: admin.FullName));
            }

            return true;
        }

        public async ValueTask<bool> CloseAppealAsync(Guid adminId, Guid appealId)
        {
            Appeal appeal = await this.appealProcessingService.RetrieveAppealByIdAsync(appealId);

            if (appeal is null || appeal.Status != AppealStatus.Open)
            {
                return false;
            }

            await this.appealProcessingService.CloseAppealAsync(appeal, adminId);

            TelegramUser author = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(appeal.AuthorId);

            if (author is not null)
            {
                await TryNotifyAsync(author, BotTexts.AppealClosedNotification(appeal.Number));
            }

            return true;
        }

        // ------------------------------------------------------------------ settings

        public async ValueTask<SettingsView> RetrieveSettingsAsync()
        {
            return new SettingsView
            {
                PaymentDetails = await this.centerSettingProcessingService
                    .RetrieveValueAsync(CenterSettingKeys.PaymentDetails),

                ContactInfo = await this.centerSettingProcessingService
                    .RetrieveValueAsync(CenterSettingKeys.ContactInfo)
            };
        }

        public async ValueTask<bool> SaveSettingsAsync(string paymentDetails, string contactInfo)
        {
            bool isValid = (paymentDetails ?? string.Empty).Trim().Length <= MaxSettingLength
                && (contactInfo ?? string.Empty).Trim().Length <= MaxSettingLength;

            if (!isValid)
            {
                return false;
            }

            await this.centerSettingProcessingService
                .SaveValueAsync(CenterSettingKeys.PaymentDetails, paymentDetails);

            await this.centerSettingProcessingService
                .SaveValueAsync(CenterSettingKeys.ContactInfo, contactInfo);

            return true;
        }

        // ------------------------------------------------------------------ leads

        public async ValueTask<List<LeadRow>> RetrieveLeadsAsync(LeadStatus? status)
        {
            IQueryable<Lead> leads = this.leadProcessingService.RetrieveAllLeads();

            if (status is not null)
            {
                leads = leads.Where(lead => lead.Status == status);
            }

            List<Lead> listed = await leads
                .OrderByDescending(lead => lead.CreatedAt)
                .Take(MaxListedLeads)
                .ToListAsync();

            Dictionary<Guid, TelegramUser> handlersById = await RetrieveUsersByIdAsync(listed
                .Where(lead => lead.HandledById is not null)
                .Select(lead => lead.HandledById.Value));

            return listed
                .Select(lead => new LeadRow
                {
                    LeadId = lead.LeadId,
                    FullName = lead.FullName,
                    PhoneNumber = lead.PhoneNumber,
                    Interest = lead.Interest,
                    Source = lead.Source,
                    Status = lead.Status,
                    Note = lead.Note,
                    CreatedAt = lead.CreatedAt,

                    HandledByName = lead.HandledById is null
                        ? null
                        : handlersById.GetValueOrDefault(lead.HandledById.Value)?.FullName
                })
                .ToList();
        }

        // A lead an admin types in after a call or a visit
        public async ValueTask<bool> AddLeadAsync(string fullName, string phoneNumber, string interest)
        {
            bool isValid = !string.IsNullOrWhiteSpace(fullName)
                && !string.IsNullOrWhiteSpace(phoneNumber)
                && fullName.Trim().Length <= MaxLeadNameLength
                && phoneNumber.Trim().Length <= MaxLeadPhoneLength
                && (interest ?? string.Empty).Trim().Length <= MaxLeadInterestLength;

            if (!isValid)
            {
                return false;
            }

            await this.leadProcessingService.CreateLeadAsync(
                fullName,
                phoneNumber,
                interest,
                source: LeadSource.Manual,
                telegramUserId: null);

            return true;
        }

        public async ValueTask<bool> UpdateLeadAsync(
            Guid adminId,
            Guid leadId,
            LeadStatus status,
            string note)
        {
            bool isValid = Enum.IsDefined(status)
                && (note ?? string.Empty).Trim().Length <= MaxLeadNoteLength;

            return isValid
                && await this.leadProcessingService.UpdateLeadAsync(leadId, status, note, adminId);
        }

        // ------------------------------------------------------------------ helpers

        private async ValueTask<List<PaymentLedgerRow>> BuildLedgerAsync(DateTime month)
        {
            List<Group> groups = await this.groupProcessingService.RetrieveAllActiveGroupsAsync();
            List<GroupStudent> memberships = await this.groupProcessingService.RetrieveAllMembershipsAsync();

            Dictionary<Guid, TelegramUser> studentsById = await RetrieveUsersByIdAsync(
                memberships.Select(membership => membership.StudentId));

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(month);

            return PaymentLedger.Build(groups, memberships, studentsById, payments);
        }

        private async ValueTask<Dictionary<Guid, TelegramUser>> RetrieveUsersByIdAsync(
            IEnumerable<Guid> userIds)
        {
            List<TelegramUser> users = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(userIds);

            return users.ToDictionary(user => user.Id);
        }

        private async ValueTask<Dictionary<Guid, string>> RetrieveGroupNamesByIdAsync() =>
            await this.groupProcessingService.RetrieveAllGroups()
                .ToDictionaryAsync(group => group.GroupId, group => group.Name);

        private async ValueTask<List<TelegramUser>> RetrieveParentsAsync(Guid studentId)
        {
            List<ParentStudentRelationship> relationships =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveRelationshipsByStudentIdsAsync(new[] { studentId });

            return await this.telegramUserProcessingService.RetrieveTelegramUsersByIdsAsync(
                relationships.Select(relationship => relationship.ParentId));
        }

        // A message that cannot be delivered (the person blocked the bot) must not fail the admin's action.
        private async ValueTask TryNotifyAsync(TelegramUser recipient, string text)
        {
            try
            {
                await this.telegramService.SendMessageAsync(
                    userTelegramId: recipient.TelegramId,
                    message: text);
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
        }

        private static bool MatchesSearch(TelegramUser user, string term)
        {
            string digits = new string(term.Where(char.IsAsciiDigit).ToArray());

            return Contains(user.FullName, term)
                || Contains(user.Username, term.TrimStart('@'))
                || (digits.Length >= 3 && Contains(
                    new string((user.PhoneNumber ?? string.Empty).Where(char.IsAsciiDigit).ToArray()),
                    digits));
        }

        private static bool Contains(string value, string term) =>
            value is not null && value.Contains(term, StringComparison.OrdinalIgnoreCase);

        private static IEnumerable<Guid> PeopleOf(Appeal appeal)
        {
            yield return appeal.AuthorId;

            if (appeal.RecipientId is not null)
            {
                yield return appeal.RecipientId.Value;
            }

            if (appeal.HandledById is not null)
            {
                yield return appeal.HandledById.Value;
            }
        }

        private static GroupRow MapGroup(
            Group group,
            Dictionary<Guid, TelegramUser> peopleById,
            int studentCount)
        {
            return new GroupRow
            {
                GroupId = group.GroupId,
                Name = group.Name,
                TeacherId = group.TeacherId,
                TeacherName = peopleById.GetValueOrDefault(group.TeacherId)?.FullName ?? "—",
                JoinCode = group.JoinCode,
                StudentCount = studentCount,
                MonthlyFee = group.MonthlyFee
            };
        }

        private ExamRow MapExam(
            Exam exam,
            Dictionary<Guid, TelegramUser> peopleById,
            Dictionary<Guid, string> groupNamesById,
            List<Result> results)
        {
            return new ExamRow
            {
                ExamId = exam.ExamId,
                Name = exam.ExamName,
                TestKey = exam.TestKey,
                TeacherName = peopleById.GetValueOrDefault(exam.CreatedByTeacherId)?.FullName ?? "—",

                GroupName = exam.GroupId is null
                    ? null
                    : groupNamesById.GetValueOrDefault(exam.GroupId.Value),

                QuestionCount = exam.QuestionCount,
                IsOpen = this.examProcessingService.IsOpen(exam),
                SubmittedCount = results.Count,

                AverageScore = results.Count == 0
                    ? null
                    : Math.Round(results.Average(result => result.ScorePercentage), 1),

                CreatedAt = exam.CreatedDate
            };
        }

        private static AppealRow MapAppeal(Appeal appeal, Dictionary<Guid, TelegramUser> peopleById)
        {
            TelegramUser author = peopleById.GetValueOrDefault(appeal.AuthorId);

            return new AppealRow
            {
                AppealId = appeal.AppealId,
                Number = appeal.Number,
                AuthorName = author?.FullName ?? "—",
                AuthorRole = author?.Role ?? TelegramUserRole.Student,
                AuthorPhoneNumber = author?.PhoneNumber,

                RecipientName = appeal.RecipientId is null
                    ? BotTexts.Administration
                    : peopleById.GetValueOrDefault(appeal.RecipientId.Value)?.FullName ?? "—",

                Status = appeal.Status,
                Text = appeal.Text,
                AnswerText = appeal.AnswerText,

                HandledByName = appeal.HandledById is null
                    ? null
                    : peopleById.GetValueOrDefault(appeal.HandledById.Value)?.FullName,

                CreatedAt = appeal.CreatedAt,
                HandledAt = appeal.HandledAt
            };
        }
    }
}
