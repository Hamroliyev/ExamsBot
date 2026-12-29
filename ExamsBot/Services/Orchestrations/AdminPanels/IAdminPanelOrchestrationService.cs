// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Leads;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.AdminPanels
{
    /// <summary>
    /// Everything the web panel shows and does. Commands return false when the
    /// target does not exist or the change is not allowed.
    /// </summary>
    public interface IAdminPanelOrchestrationService
    {
        // Null unless the user exists, is registered and is an admin
        ValueTask<TelegramUser> RetrieveAdminAsync(Guid userId);

        ValueTask<DashboardView> RetrieveDashboardAsync();

        ValueTask<List<UserRow>> RetrieveUsersAsync(string search, TelegramUserRole? role);
        ValueTask<bool> ChangeUserRoleAsync(Guid userId, TelegramUserRole role);

        // Null when there is no such person
        ValueTask<UserDetailView> RetrieveUserDetailAsync(Guid userId);

        ValueTask<List<GroupRow>> RetrieveGroupsAsync();
        ValueTask<GroupDetailView> RetrieveGroupDetailAsync(Guid groupId, DateTime month);
        ValueTask<bool> SetGroupFeeAsync(Guid groupId, decimal monthlyFee);

        // Teachers and admins, who can lead a group
        ValueTask<List<UserRow>> RetrieveTeacherOptionsAsync();

        // Registered students who are not in the group yet
        ValueTask<List<UserRow>> RetrieveStudentOptionsAsync(Guid groupId);

        // Returns the new group's id, or null when the name or the teacher is not acceptable
        ValueTask<Guid?> CreateGroupAsync(Guid teacherId, string name);

        ValueTask<bool> RenameGroupAsync(Guid groupId, string name);
        ValueTask<bool> ChangeGroupTeacherAsync(Guid groupId, Guid teacherId);
        ValueTask<bool> AddStudentToGroupAsync(Guid groupId, Guid studentId);
        ValueTask<bool> RemoveStudentFromGroupAsync(Guid groupId, Guid studentId);

        ValueTask<List<ExamRow>> RetrieveExamsAsync();
        ValueTask<ExamDetailView> RetrieveExamDetailAsync(Guid examId);

        ValueTask<PaymentsView> RetrievePaymentsAsync(DateTime month);

        ValueTask<bool> RecordPaymentAsync(
            Guid adminId,
            Guid groupId,
            Guid studentId,
            DateTime month,
            decimal amount);

        ValueTask<bool> RemovePaymentAsync(Guid paymentId);

        ValueTask<List<AppealRow>> RetrieveAppealsAsync(AppealStatus? status);
        ValueTask<AppealRow> RetrieveAppealAsync(Guid appealId);
        ValueTask<bool> AnswerAppealAsync(Guid adminId, Guid appealId, string answerText);
        ValueTask<bool> CloseAppealAsync(Guid adminId, Guid appealId);

        ValueTask<SettingsView> RetrieveSettingsAsync();

        // An empty text clears the setting. Returns false when a text is too long.
        ValueTask<bool> SaveSettingsAsync(string paymentDetails, string contactInfo);

        ValueTask<List<LeadRow>> RetrieveLeadsAsync(LeadStatus? status);
        ValueTask<bool> AddLeadAsync(string fullName, string phoneNumber, string interest);
        ValueTask<bool> UpdateLeadAsync(Guid adminId, Guid leadId, LeadStatus status, string note);
    }
}
