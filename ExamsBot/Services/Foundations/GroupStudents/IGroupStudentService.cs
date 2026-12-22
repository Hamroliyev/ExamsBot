// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.GroupStudents;

namespace ExamsBot.Services.Foundations.GroupStudents
{
    public interface IGroupStudentService
    {
        ValueTask<GroupStudent> AddGroupStudentAsync(GroupStudent groupStudent);
        IQueryable<GroupStudent> RetrieveAllGroupStudents();
        ValueTask<GroupStudent> RetrieveGroupStudentByIdAsync(Guid groupStudentId);
        ValueTask<GroupStudent> ModifyGroupStudentAsync(GroupStudent groupStudent);
        ValueTask<GroupStudent> RemoveGroupStudentAsync(GroupStudent groupStudent);
    }
}
