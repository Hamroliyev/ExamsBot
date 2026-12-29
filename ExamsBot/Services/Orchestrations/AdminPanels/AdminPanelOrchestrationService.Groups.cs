// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.AdminPanels;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Orchestrations.AdminPanels
{
    public partial class AdminPanelOrchestrationService
    {
        private const int MaxGroupNameLength = 100;

        // People who can lead a group: teachers and admins
        public async ValueTask<List<UserRow>> RetrieveTeacherOptionsAsync()
        {
            List<TelegramUser> staff = await this.telegramUserProcessingService
                .RetrieveAllTelegramUsers()
                .Where(user => user.IsFullyRegistered
                    && (user.Role == TelegramUserRole.Teacher || user.Role == TelegramUserRole.Admin))
                .ToListAsync();

            return staff.OrderBy(user => user.FullName).Select(MapUser).ToList();
        }

        // Registered students who are not in the group yet
        public async ValueTask<List<UserRow>> RetrieveStudentOptionsAsync(Guid groupId)
        {
            List<Guid> memberIds = await this.groupProcessingService
                .RetrieveStudentIdsByGroupIdAsync(groupId);

            List<TelegramUser> students = await this.telegramUserProcessingService
                .RetrieveAllTelegramUsers()
                .Where(user => user.IsFullyRegistered && user.Role == TelegramUserRole.Student)
                .ToListAsync();

            return students
                .Where(student => !memberIds.Contains(student.Id))
                .OrderBy(student => student.FullName)
                .Select(MapUser)
                .ToList();
        }

        // Returns the new group's id, or null when the name or the teacher is not acceptable
        public async ValueTask<Guid?> CreateGroupAsync(Guid teacherId, string name)
        {
            string groupName = NormalizeGroupName(name);

            if (groupName is null || await RetrieveStaffAsync(teacherId) is null)
            {
                return null;
            }

            Group group = await this.groupProcessingService.CreateGroupAsync(teacherId, groupName);

            return group.GroupId;
        }

        public async ValueTask<bool> RenameGroupAsync(Guid groupId, string name)
        {
            string groupName = NormalizeGroupName(name);
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (groupName is null || group is null)
            {
                return false;
            }

            await this.groupProcessingService.RenameGroupAsync(group, groupName);

            return true;
        }

        public async ValueTask<bool> ChangeGroupTeacherAsync(Guid groupId, Guid teacherId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);
            TelegramUser teacher = await RetrieveStaffAsync(teacherId);

            if (group is null || teacher is null)
            {
                return false;
            }

            if (group.TeacherId == teacherId)
            {
                return true;
            }

            await this.groupProcessingService.ChangeTeacherAsync(group, teacherId);
            await TryNotifyAsync(teacher, BotTexts.GroupAssignedToYou(group.Name));

            return true;
        }

        public async ValueTask<bool> AddStudentToGroupAsync(Guid groupId, Guid studentId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            TelegramUser student = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(studentId);

            bool isAllowed = group is not null
                && student is not null
                && student.IsFullyRegistered
                && student.Role == TelegramUserRole.Student;

            if (!isAllowed ||
                !await this.groupProcessingService.AddStudentToGroupAsync(groupId, studentId))
            {
                return false;
            }

            await TryNotifyAsync(student, BotTexts.JoinedGroup(group.Name));

            return true;
        }

        public async ValueTask<bool> RemoveStudentFromGroupAsync(Guid groupId, Guid studentId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            TelegramUser student = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(studentId);

            bool isRemoved = group is not null
                && student is not null
                && await this.groupProcessingService.RemoveStudentFromGroupAsync(groupId, studentId);

            if (isRemoved)
            {
                await TryNotifyAsync(student, BotTexts.YouWereRemovedFromGroup(group.Name));
            }

            return isRemoved;
        }

        private async ValueTask<TelegramUser> RetrieveStaffAsync(Guid userId)
        {
            TelegramUser user = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(userId);

            bool isStaff = user is not null
                && user.IsFullyRegistered
                && (user.Role == TelegramUserRole.Teacher || user.Role == TelegramUserRole.Admin);

            return isStaff ? user : null;
        }

        // One line, trimmed; null when it is empty or too long
        private static string NormalizeGroupName(string name)
        {
            string groupName = string.Join(' ', (name ?? string.Empty).Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).Trim();

            return groupName.Length == 0 || groupName.Length > MaxGroupNameLength ? null : groupName;
        }
    }
}
