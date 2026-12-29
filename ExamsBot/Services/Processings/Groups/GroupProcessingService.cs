// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Services.Foundations.Groups;
using ExamsBot.Services.Foundations.GroupStudents;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Groups
{
    public class GroupProcessingService : IGroupProcessingService
    {
        private readonly IGroupService groupService;
        private readonly IGroupStudentService groupStudentService;

        public GroupProcessingService(
            IGroupService groupService,
            IGroupStudentService groupStudentService)
        {
            this.groupService = groupService;
            this.groupStudentService = groupStudentService;
        }

        public async ValueTask<Group> CreateGroupAsync(Guid teacherId, string name)
        {
            var group = new Group
            {
                GroupId = Guid.NewGuid(),
                Name = name,
                TeacherId = teacherId,
                JoinCode = await GenerateUniqueJoinCodeAsync(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await this.groupService.AddGroupAsync(group);
        }

        public IQueryable<Group> RetrieveAllGroups() =>
            this.groupService.RetrieveAllGroups();

        public async ValueTask<List<Group>> RetrieveGroupsByTeacherIdAsync(Guid teacherId) =>
            await this.groupService.RetrieveAllGroups()
                .Where(group => group.TeacherId == teacherId && group.IsActive)
                .OrderBy(group => group.Name)
                .ToListAsync();

        public async ValueTask<Group> RetrieveGroupByIdAsync(Guid groupId) =>
            await this.groupService.RetrieveAllGroups()
                .FirstOrDefaultAsync(group => group.GroupId == groupId);

        public async ValueTask<Group> RetrieveGroupByJoinCodeAsync(string joinCode)
        {
            string code = (joinCode ?? string.Empty).Trim();

            return await this.groupService.RetrieveAllGroups()
                .FirstOrDefaultAsync(group => group.JoinCode == code && group.IsActive);
        }

        public async ValueTask<bool> AddStudentToGroupAsync(Guid groupId, Guid studentId)
        {
            bool isAlreadyMember = await this.groupStudentService.RetrieveAllGroupStudents()
                .AnyAsync(member => member.GroupId == groupId && member.StudentId == studentId);

            if (isAlreadyMember)
            {
                return false;
            }

            await this.groupStudentService.AddGroupStudentAsync(new GroupStudent
            {
                GroupStudentId = Guid.NewGuid(),
                GroupId = groupId,
                StudentId = studentId,
                JoinedAt = DateTime.UtcNow
            });

            return true;
        }

        public async ValueTask<List<Guid>> RetrieveStudentIdsByGroupIdAsync(Guid groupId) =>
            await this.groupStudentService.RetrieveAllGroupStudents()
                .Where(member => member.GroupId == groupId)
                .Select(member => member.StudentId)
                .ToListAsync();

        // Teachers of the active groups these students belong to
        public async ValueTask<List<Guid>> RetrieveTeacherIdsByStudentIdsAsync(
            IEnumerable<Guid> studentIds)
        {
            List<Guid> ids = studentIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<Guid>();
            }

            List<Guid> groupIds = await this.groupStudentService.RetrieveAllGroupStudents()
                .Where(member => ids.Contains(member.StudentId))
                .Select(member => member.GroupId)
                .Distinct()
                .ToListAsync();

            return await this.groupService.RetrieveAllGroups()
                .Where(group => groupIds.Contains(group.GroupId) && group.IsActive)
                .Select(group => group.TeacherId)
                .Distinct()
                .ToListAsync();
        }

        public async ValueTask<List<Group>> RetrieveAllActiveGroupsAsync() =>
            await this.groupService.RetrieveAllGroups()
                .Where(group => group.IsActive)
                .OrderBy(group => group.Name)
                .ToListAsync();

        public async ValueTask<List<Group>> RetrieveGroupsByStudentIdAsync(Guid studentId)
        {
            List<Guid> groupIds = await this.groupStudentService.RetrieveAllGroupStudents()
                .Where(member => member.StudentId == studentId)
                .Select(member => member.GroupId)
                .ToListAsync();

            return await this.groupService.RetrieveAllGroups()
                .Where(group => groupIds.Contains(group.GroupId) && group.IsActive)
                .OrderBy(group => group.Name)
                .ToListAsync();
        }

        public async ValueTask<List<GroupStudent>> RetrieveAllMembershipsAsync() =>
            await this.groupStudentService.RetrieveAllGroupStudents().ToListAsync();

        public async ValueTask<Group> SetMonthlyFeeAsync(Group group, decimal monthlyFee)
        {
            group.MonthlyFee = monthlyFee;
            group.UpdatedAt = DateTime.UtcNow;

            return await this.groupService.ModifyGroupAsync(group);
        }

        public async ValueTask<Group> RenameGroupAsync(Group group, string name)
        {
            group.Name = name;
            group.UpdatedAt = DateTime.UtcNow;

            return await this.groupService.ModifyGroupAsync(group);
        }

        public async ValueTask<Group> ChangeTeacherAsync(Group group, Guid teacherId)
        {
            group.TeacherId = teacherId;
            group.UpdatedAt = DateTime.UtcNow;

            return await this.groupService.ModifyGroupAsync(group);
        }

        public async ValueTask<bool> RemoveStudentFromGroupAsync(Guid groupId, Guid studentId)
        {
            GroupStudent membership = await this.groupStudentService.RetrieveAllGroupStudents()
                .FirstOrDefaultAsync(member =>
                    member.GroupId == groupId && member.StudentId == studentId);

            if (membership is null)
            {
                return false;
            }

            await this.groupStudentService.RemoveGroupStudentAsync(membership);

            return true;
        }

        private async ValueTask<string> GenerateUniqueJoinCodeAsync()
        {
            while (true)
            {
                string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

                bool isTaken = await this.groupService.RetrieveAllGroups()
                    .AnyAsync(group => group.JoinCode == code);

                if (!isTaken)
                {
                    return code;
                }
            }
        }
    }
}
