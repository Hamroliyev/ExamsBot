// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.GroupStudents;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<GroupStudent> GroupStudents { get; set; }

        public async ValueTask<GroupStudent> InsertGroupStudentAsync(GroupStudent groupStudent) =>
            await InsertAsync(groupStudent);

        public IQueryable<GroupStudent> SelectAllGroupStudents() =>
            SelectAll<GroupStudent>();

        public async ValueTask<GroupStudent> SelectGroupStudentByIdAsync(Guid groupStudentId) =>
            await SelectAsync<GroupStudent>(groupStudentId);

        public async ValueTask<GroupStudent> UpdateGroupStudentAsync(GroupStudent groupStudent) =>
            await UpdateAsync(groupStudent);

        public async ValueTask<GroupStudent> DeleteGroupStudentAsync(GroupStudent groupStudent) =>
            await DeleteAsync(groupStudent);
    }
}
