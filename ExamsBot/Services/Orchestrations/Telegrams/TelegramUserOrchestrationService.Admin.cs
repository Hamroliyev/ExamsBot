// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Linq;
using ExamsBot.Models.Appeals;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.LoginCodes;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        // Admin: give a registered user the teacher role
        private async ValueTask StartTeacherAssignmentAsync(TelegramUser user)
        {
            await SetConversationAsync(user, ConversationState.AssigningTeacherPhone);
            await SendAsync(user, BotTexts.AskTeacherPhone, CancelKeyboard());
        }

        private async ValueTask AssignTeacherByPhoneAsync(TelegramUser admin, string phoneNumber)
        {
            TelegramUser target = await this.telegramUserProcessingService
                .RetrieveTelegramUserByPhoneNumberAsync(phoneNumber);

            if (target is null || !target.IsFullyRegistered)
            {
                await SendAsync(admin, BotTexts.UserByPhoneNotFound);

                return;
            }

            await ResetConversationAsync(admin);

            if (IsStaff(target))
            {
                await SendMenuAsync(admin, BotTexts.AlreadyStaff(target.FullName));

                return;
            }

            target.Role = TelegramUserRole.Teacher;
            target.ConversationState = ConversationState.None;
            target.ConversationData = null;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(target);
            await SendMenuAsync(admin, BotTexts.TeacherAssigned(target.FullName));
            await TryNotifyAsync(target, BotTexts.YouAreTeacherNow, MenuKeyboard(target.Role));
        }

        // Admin: a one-time code to sign in to the web panel
        private async ValueTask ShowWebPanelLoginAsync(TelegramUser admin)
        {
            string code = this.loginCodeService.IssueCode(admin.Id);

            await SendMenuAsync(admin, BotTexts.WebPanelLogin(
                panelUrl: this.adminPanelUrl,
                code: code,
                validMinutes: (int)LoginCodeService.CodeLifetime.TotalMinutes));
        }

        private async ValueTask ShowStatisticsAsync(TelegramUser user)
        {
            IQueryable<TelegramUser> registeredUsers = this.telegramUserProcessingService
                .RetrieveAllTelegramUsers()
                .Where(telegramUser => telegramUser.IsFullyRegistered);

            int studentCount = await registeredUsers
                .CountAsync(telegramUser => telegramUser.Role == TelegramUserRole.Student);

            int teacherCount = await registeredUsers
                .CountAsync(telegramUser => telegramUser.Role == TelegramUserRole.Teacher);

            int parentCount = await registeredUsers
                .CountAsync(telegramUser => telegramUser.Role == TelegramUserRole.Parent);

            int groupCount = await this.groupProcessingService.RetrieveAllGroups().CountAsync();
            int examCount = await this.examProcessingService.RetrieveAllExams().CountAsync();
            int resultCount = await this.resultProcessingService.RetrieveAllResults().CountAsync();

            int openAppealCount = await this.appealProcessingService.RetrieveAllAppeals()
                .CountAsync(appeal => appeal.Status == AppealStatus.Open);

            await SendMenuAsync(user, BotTexts.Statistics(
                studentCount,
                teacherCount,
                parentCount,
                groupCount,
                examCount,
                resultCount,
                openAppealCount));
        }
    }
}
