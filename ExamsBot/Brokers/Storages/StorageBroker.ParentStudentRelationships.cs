// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<ParentStudentRelationship> ParentStudentRelationships { get; set; }

        public async ValueTask<ParentStudentRelationship> InsertParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            await InsertAsync(parentStudentRelationship);

        public IQueryable<ParentStudentRelationship> SelectAllParentStudentRelationships() =>
            SelectAll<ParentStudentRelationship>();

        public async ValueTask<ParentStudentRelationship> SelectParentStudentRelationshipByIdAsync(Guid parentStudentRelationshipId) =>
            await SelectAsync<ParentStudentRelationship>(parentStudentRelationshipId);

        public async ValueTask<ParentStudentRelationship> UpdateParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            await UpdateAsync(parentStudentRelationship);

        public async ValueTask<ParentStudentRelationship> DeleteParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            await DeleteAsync(parentStudentRelationship);
    }
}
