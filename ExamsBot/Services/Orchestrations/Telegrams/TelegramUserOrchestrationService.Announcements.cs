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
        private const int MaxAnnouncementLength = 1000;

        // Teacher or admin: one message to a group's students and their parents —
        // 1) choose the group, 2) write the text
        private async ValueTask StartAnnouncementAsync(TelegramUser staff)
        {
            await ResetConversationAsync(staff);
            List<Group> groups = await RetrieveManagedGroupsAsync(staff);

            if (groups.Count == 0)
            {
                await SendMenuAsync(staff, BotTexts.NoGroups);

                return;
            }

            IEnumerable<(string, string)> buttons = groups.Select(group =>
                (group.Name, Callback(CallbackActions.AnnouncementGroup, group.GroupId)));

            if (groups.Count > 1)
            {
                buttons = buttons.Append((
                    BotTexts.AllGroupsButton,
                    $"{CallbackActions.AnnouncementGroup}:{CallbackActions.AllGroups}"));
            }

            await SendAsync(staff, BotTexts.ChooseAnnouncementGroup, InlineList(buttons));
        }

        private async ValueTask SelectAnnouncementGroupAsync(TelegramUser staff, string argument)
        {
            List<Group> groups = await RetrieveAnnouncementGroupsAsync(staff, argument);

            if (groups.Count == 0)
            {
                await SendAsync(staff, BotTexts.NotFound);

                return;
            }

            await SetConversationAsync(staff, ConversationState.WritingAnnouncement, data: argument);

            await SendAsync(
                staff,
                BotTexts.AskAnnouncementText(AnnouncementAudience(groups, argument)),
                CancelKeyboard());
        }

        private async ValueTask SendAnnouncementAsync(TelegramUser staff, string text)
        {
            if (text.Length > MaxAnnouncementLength)
            {
                await SendAsync(staff, BotTexts.AnnouncementTooLong);

                return;
            }

            string argument = staff.ConversationData;
            List<Group> groups = await RetrieveAnnouncementGroupsAsync(staff, argument);
            await ResetConversationAsync(staff);

            if (groups.Count == 0)
            {
                await SendMenuAsync(staff, BotTexts.NotFound);

                return;
            }

            var studentIds = new HashSet<Guid>();

            foreach (Group group in groups)
            {
                studentIds.UnionWith(await this.groupProcessingService
                    .RetrieveStudentIdsByGroupIdAsync(group.GroupId));
            }

            List<ParentStudentRelationship> relationships =
                await this.parentStudentRelationshipProcessingService
                    .RetrieveRelationshipsByStudentIdsAsync(studentIds);

            // Someone in two of the groups, or a parent of two students, gets it once
            List<TelegramUser> recipients = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(studentIds
                    .Concat(relationships.Select(relationship => relationship.ParentId))
                    .Where(recipientId => recipientId != staff.Id));

            string announcement = BotTexts.Announcement(
                audience: AnnouncementAudience(groups, argument),
                text: text,
                authorName: staff.FullName);

            foreach (TelegramUser recipient in recipients)
            {
                await TryNotifyAsync(recipient, announcement);
            }

            await SendMenuAsync(staff, BotTexts.AnnouncementSent(recipients.Count));
        }

        // The groups the staff member chose and may write to: one of theirs, or all of theirs
        private async ValueTask<List<Group>> RetrieveAnnouncementGroupsAsync(
            TelegramUser staff,
            string argument)
        {
            List<Group> managedGroups = await RetrieveManagedGroupsAsync(staff);

            if (argument == CallbackActions.AllGroups)
            {
                return managedGroups;
            }

            return Guid.TryParseExact(argument, "N", out Guid groupId)
                ? managedGroups.Where(group => group.GroupId == groupId).ToList()
                : new List<Group>();
        }

        private static string AnnouncementAudience(List<Group> groups, string argument) =>
            argument == CallbackActions.AllGroups ? BotTexts.AllGroups : groups[0].Name;
    }
}
