// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;

namespace ExamsBot.Services.Processings.Groups
{
    public interface IGroupProcessingService
    {
        ValueTask<Group> CreateGroupAsync(Guid teacherId, string name);
        IQueryable<Group> RetrieveAllGroups();
        ValueTask<List<Group>> RetrieveGroupsByTeacherIdAsync(Guid teacherId);
        ValueTask<Group> RetrieveGroupByIdAsync(Guid groupId);
        ValueTask<Group> RetrieveGroupByJoinCodeAsync(string joinCode);
        ValueTask<bool> AddStudentToGroupAsync(Guid groupId, Guid studentId);
        ValueTask<List<Guid>> RetrieveStudentIdsByGroupIdAsync(Guid groupId);
        ValueTask<List<Guid>> RetrieveTeacherIdsByStudentIdsAsync(IEnumerable<Guid> studentIds);
        ValueTask<List<Group>> RetrieveAllActiveGroupsAsync();
        ValueTask<List<Group>> RetrieveGroupsByStudentIdAsync(Guid studentId);
        ValueTask<List<GroupStudent>> RetrieveAllMembershipsAsync();
        ValueTask<Group> SetMonthlyFeeAsync(Group group, decimal monthlyFee);
        ValueTask<Group> RenameGroupAsync(Group group, string name);
        ValueTask<Group> ChangeTeacherAsync(Group group, Guid teacherId);

        // Returns false when the student was not in the group
        ValueTask<bool> RemoveStudentFromGroupAsync(Guid groupId, Guid studentId);
    }
}
