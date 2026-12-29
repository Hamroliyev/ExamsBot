// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxGroupNameLength = 100;

        // Teacher: create a group
        private async ValueTask StartGroupCreationAsync(TelegramUser user)
        {
            await SetConversationAsync(user, ConversationState.CreatingGroupName);
            await SendAsync(user, BotTexts.AskGroupName, CancelKeyboard());
        }

        private async ValueTask CreateGroupFromNameAsync(TelegramUser user, string name)
        {
            if (name.Length > MaxGroupNameLength)
            {
                await SendAsync(user, BotTexts.GroupNameTooLong);

                return;
            }

            Group group = await this.groupProcessingService
                .CreateGroupAsync(user.Id, SingleLine(name));

            await ResetConversationAsync(user);
            await SendMenuAsync(user, BotTexts.GroupCreated(
                name: group.Name,
                joinCode: group.JoinCode,
                joinLink: await BuildGroupLinkAsync(group.JoinCode)));
        }

        // Teacher: browse groups
        private async ValueTask ShowGroupsAsync(TelegramUser user)
        {
            List<Group> groups = await RetrieveManagedGroupsAsync(user);

            if (groups.Count == 0)
            {
                await SendMenuAsync(user, BotTexts.NoGroups);

                return;
            }

            await SendAsync(user, BotTexts.ChooseGroup, InlineList(groups.Select(group =>
                (group.Name, Callback(CallbackActions.Group, group.GroupId)))));
        }

        private async ValueTask ShowGroupCardAsync(TelegramUser user, Guid groupId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null || !CanManage(user, group.TeacherId))
            {
                await SendAsync(user, BotTexts.NotFound);

                return;
            }

            List<Guid> studentIds = await this.groupProcessingService
                .RetrieveStudentIdsByGroupIdAsync(groupId);

            List<TelegramUser> students = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(studentIds);

            List<string> studentNames = students
                .Select(student => student.FullName)
                .OrderBy(fullName => fullName)
                .Take(MaxListedRows)
                .ToList();

            var buttons = new List<(string, string)>
            {
                (BotTexts.RenameGroupButton, Callback(CallbackActions.RenameGroup, groupId)),
                (BotTexts.RemoveStudentButton, Callback(CallbackActions.GroupStudentsToRemove, groupId))
            };

            // Only an admin can set what the group costs
            if (user.Role == TelegramUserRole.Admin)
            {
                buttons.Add((BotTexts.SetGroupFeeButton, Callback(CallbackActions.GroupFee, groupId)));
            }

            await SendAsync(
                user,
                BotTexts.GroupCard(
                    name: group.Name,
                    joinCode: group.JoinCode,
                    joinLink: await BuildGroupLinkAsync(group.JoinCode),
                    monthlyFee: group.MonthlyFee,
                    studentNames: studentNames),
                InlineList(buttons));
        }

        // Student: join a group with its code
        private async ValueTask StartJoiningGroupAsync(TelegramUser user)
        {
            await SetConversationAsync(user, ConversationState.JoiningGroupCode);
            await SendAsync(user, BotTexts.AskJoinCode, CancelKeyboard());
        }

        private async ValueTask JoinGroupByCodeAsync(TelegramUser user, string joinCode)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByJoinCodeAsync(joinCode);

            if (group is null)
            {
                await SendAsync(user, BotTexts.GroupNotFound);

                return;
            }

            bool isAdded = await this.groupProcessingService
                .AddStudentToGroupAsync(group.GroupId, user.Id);

            await ResetConversationAsync(user);

            if (!isAdded)
            {
                await SendMenuAsync(user, BotTexts.AlreadyInGroup(group.Name));

                return;
            }

            await SendMenuAsync(user, BotTexts.JoinedGroup(group.Name));

            TelegramUser teacher = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(group.TeacherId);

            if (teacher is not null)
            {
                await TryNotifyAsync(teacher, BotTexts.StudentJoinedGroup(user.FullName, group.Name));
            }
        }

        private static string SingleLine(string text) =>
            string.Join(' ', text.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
