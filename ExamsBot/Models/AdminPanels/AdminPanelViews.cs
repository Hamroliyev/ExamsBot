// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Payments;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.AdminPanels
{
    // Read-only shapes the web panel's pages show. All times are UTC as stored.

    public class DashboardView
    {
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int ParentCount { get; set; }
        public int GroupCount { get; set; }
        public int ExamCount { get; set; }
        public int OpenExamCount { get; set; }
        public int ResultCount { get; set; }
        public int OpenAppealCount { get; set; }
        public int NewLeadCount { get; set; }
        public DateTime Month { get; set; }
        public decimal Expected { get; set; }
        public decimal Collected { get; set; }
        public decimal Debt { get; set; }
        public int DebtorCount { get; set; }
    }

    public class UserRow
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PhoneNumber { get; set; }
        public TelegramUserRole Role { get; set; }
        public bool IsFullyRegistered { get; set; }
        public DateTime RegisteredAt { get; set; }
    }

    // A group as it matters to one person: where they study (with this month's payment)
    // or where they teach
    public class UserGroupRow
    {
        public Guid GroupId { get; set; }
        public string Name { get; set; }
        public string TeacherName { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal Paid { get; set; }
        public decimal Debt { get; set; }
    }

    public class UserResultRow
    {
        public Guid ExamId { get; set; }
        public string ExamName { get; set; }
        public int CorrectCount { get; set; }
        public int TotalQuestions { get; set; }
        public decimal ScorePercentage { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    public class UserDetailView
    {
        public UserRow User { get; set; }
        public DateTime Month { get; set; }
        public List<UserGroupRow> StudyGroups { get; set; } = new List<UserGroupRow>();
        public List<UserGroupRow> TaughtGroups { get; set; } = new List<UserGroupRow>();
        public List<UserResultRow> Results { get; set; } = new List<UserResultRow>();
        public int LessonCount { get; set; }
        public int PresentCount { get; set; }
        public List<DateTime> AbsentDates { get; set; } = new List<DateTime>();
        public List<PaymentRow> Payments { get; set; } = new List<PaymentRow>();
        public List<UserRow> Parents { get; set; } = new List<UserRow>();
        public List<UserRow> Children { get; set; } = new List<UserRow>();
        public List<AppealRow> Appeals { get; set; } = new List<AppealRow>();

        // True when there is nothing to show beyond the person's own details
        public bool IsEmpty =>
            StudyGroups.Count == 0
            && TaughtGroups.Count == 0
            && Results.Count == 0
            && Payments.Count == 0
            && Parents.Count == 0
            && Children.Count == 0
            && Appeals.Count == 0;
    }

    public class GroupRow
    {
        public Guid GroupId { get; set; }
        public string Name { get; set; }
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string JoinCode { get; set; }
        public int StudentCount { get; set; }
        public decimal MonthlyFee { get; set; }
    }

    public class GroupStudentRow
    {
        public Guid StudentId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        // Lesson date -> was present. A date missing here means the student was not marked.
        public Dictionary<DateTime, bool> Attendance { get; set; } = new Dictionary<DateTime, bool>();

        public decimal Paid { get; set; }
        public decimal Debt { get; set; }
    }

    public class GroupDetailView
    {
        public GroupRow Group { get; set; }
        public DateTime Month { get; set; }
        public List<DateTime> LessonDates { get; set; } = new List<DateTime>();
        public List<GroupStudentRow> Students { get; set; } = new List<GroupStudentRow>();
    }

    public class ExamRow
    {
        public Guid ExamId { get; set; }
        public string Name { get; set; }
        public string TestKey { get; set; }
        public string TeacherName { get; set; }
        public string GroupName { get; set; }
        public int QuestionCount { get; set; }
        public bool IsOpen { get; set; }
        public int SubmittedCount { get; set; }
        public decimal? AverageScore { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ExamResultRow
    {
        public int Rank { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public string PhoneNumber { get; set; }
        public int CorrectCount { get; set; }
        public int TotalQuestions { get; set; }
        public decimal ScorePercentage { get; set; }
        public List<int> WrongQuestionNumbers { get; set; } = new List<int>();
        public DateTime SubmittedAt { get; set; }
    }

    public class ExamDetailView
    {
        public ExamRow Exam { get; set; }
        public string CorrectAnswers { get; set; }
        public List<ExamResultRow> Results { get; set; } = new List<ExamResultRow>();
    }

    public class PaymentRow
    {
        public Guid PaymentId { get; set; }
        public string StudentName { get; set; }
        public string GroupName { get; set; }
        public decimal Amount { get; set; }
        public DateTime PeriodMonth { get; set; }
        public string RecordedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PaymentsView
    {
        public DateTime Month { get; set; }
        public List<PaymentLedgerRow> Ledger { get; set; } = new List<PaymentLedgerRow>();
        public List<PaymentRow> Payments { get; set; } = new List<PaymentRow>();
        public decimal Expected { get; set; }
        public decimal Collected { get; set; }
        public decimal Debt { get; set; }
    }

    public class SettingsView
    {
        public string PaymentDetails { get; set; }
        public string ContactInfo { get; set; }
    }

    public class LeadRow
    {
        public Guid LeadId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Interest { get; set; }
        public LeadSource Source { get; set; }
        public LeadStatus Status { get; set; }
        public string Note { get; set; }
        public string HandledByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AppealRow
    {
        public Guid AppealId { get; set; }
        public int Number { get; set; }
        public string AuthorName { get; set; }
        public TelegramUserRole AuthorRole { get; set; }
        public string AuthorPhoneNumber { get; set; }
        public string RecipientName { get; set; }
        public AppealStatus Status { get; set; }
        public string Text { get; set; }
        public string AnswerText { get; set; }
        public string HandledByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? HandledAt { get; set; }
    }
}
