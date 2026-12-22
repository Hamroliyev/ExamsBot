// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Foundations.ParentStudentRelationships
{
    public interface IParentStudentRelationshipService
    {
        ValueTask<ParentStudentRelationship> AddParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
        IQueryable<ParentStudentRelationship> RetrieveAllParentStudentRelationships();
        ValueTask<ParentStudentRelationship> RetrieveParentStudentRelationshipByIdAsync(Guid parentStudentRelationshipId);
        ValueTask<ParentStudentRelationship> ModifyParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
        ValueTask<ParentStudentRelationship> RemoveParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship);
    }
}
