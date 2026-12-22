// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<ParentStudentRelationship> InsertParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
        IQueryable<ParentStudentRelationship> SelectAllParentStudentRelationships();
        ValueTask<ParentStudentRelationship> SelectParentStudentRelationshipByIdAsync(Guid parentStudentRelationshipId);
        ValueTask<ParentStudentRelationship> UpdateParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
        ValueTask<ParentStudentRelationship> DeleteParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
    }
}
