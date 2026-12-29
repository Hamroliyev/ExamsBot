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
        // Teacher or admin: rename a group (from the group card)
        private async ValueTask StartRenamingGroupAsync(TelegramUser staff, Guid groupId)
        {
            Group group = await RetrieveManagedGroupAsync(staff, groupId);

            if (group is null)
            {
                return;
            }

            await SetConversationAsync(
                staff,
                ConversationState.RenamingGroup,
                data: groupId.ToString("N"));

            await SendAsync(staff, BotTexts.AskNewGroupName(group.Name), CancelKeyboard());
        }

        private async ValueTask RenameGroupFromTextAsync(TelegramUser staff, string name)
        {
            if (name.Length > MaxGroupNameLength)
            {
                await SendAsync(staff, BotTexts.GroupNameTooLong);

                return;
            }

            Group group = Guid.TryParseExact(staff.ConversationData, "N", out Guid groupId)
                ? await RetrieveManagedGroupAsync(staff, groupId)
                : null;

            await ResetConversationAsync(staff);

            if (group is null)
            {
                return;
            }

            string oldName = group.Name;
            await this.groupProcessingService.RenameGroupAsync(group, SingleLine(name));
            await SendMenuAsync(staff, BotTexts.GroupRenamed(oldName, group.Name));
        }

        // Teacher or admin: take a student out of a group — 1) open the list, 2) tap the student
        private async ValueTask ShowGroupStudentsToRemoveAsync(TelegramUser staff, Guid groupId)
        {
            Group group = await RetrieveManagedGroupAsync(staff, groupId);

            if (group is null)
            {
                return;
            }

            List<TelegramUser> students = await RetrieveGroupStudentsAsync(groupId);

            if (students.Count == 0)
            {
                await SendAsync(staff, BotTexts.GroupHasNoStudents);

                return;
            }

            await SetConversationAsync(
                staff,
                ConversationState.RemovingGroupStudent,
                data: groupId.ToString("N"));

            await SendAsync(
                staff,
                BotTexts.ChooseStudentToRemove(group.Name),
                InlineList(students.Select(student =>
                    (student.FullName, Callback(CallbackActions.RemoveGroupStudent, student.Id)))));
        }

        private async ValueTask RemoveGroupStudentAsync(TelegramUser staff, Guid studentId)
        {
            // The group comes from the conversation, so an old list cannot remove from another group
            Group group = staff.ConversationState == ConversationState.RemovingGroupStudent
                && Guid.TryParseExact(staff.ConversationData, "N", out Guid groupId)
                    ? await RetrieveManagedGroupAsync(staff, groupId)
                    : null;

            if (group is null)
            {
                if (staff.ConversationState != ConversationState.RemovingGroupStudent)
                {
                    await SendAsync(staff, BotTexts.RemovalListExpired);
                }

                return;
            }

            TelegramUser student = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(studentId);

            bool isRemoved = student is not null
                && await this.groupProcessingService
                    .RemoveStudentFromGroupAsync(group.GroupId, studentId);

            await ResetConversationAsync(staff);

            if (!isRemoved)
            {
                await SendAsync(staff, BotTexts.NotFound);

                return;
            }

            await SendAsync(staff, BotTexts.StudentRemovedFromGroup(student.FullName, group.Name));
            await TryNotifyAsync(student, BotTexts.YouWereRemovedFromGroup(group.Name));
        }
    }
}
