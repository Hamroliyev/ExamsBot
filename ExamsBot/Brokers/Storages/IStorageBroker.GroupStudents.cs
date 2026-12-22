// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.GroupStudents;

namespace ExamsBot.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<GroupStudent> InsertGroupStudentAsync(GroupStudent groupStudent);
        IQueryable<GroupStudent> SelectAllGroupStudents();
        ValueTask<GroupStudent> SelectGroupStudentByIdAsync(Guid groupStudentId);
        ValueTask<GroupStudent> UpdateGroupStudentAsync(GroupStudent groupStudent);
        ValueTask<GroupStudent> DeleteGroupStudentAsync(GroupStudent groupStudent);
    }
}
