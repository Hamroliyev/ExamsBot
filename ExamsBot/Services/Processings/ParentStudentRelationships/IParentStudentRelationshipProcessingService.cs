// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Processings.ParentStudentRelationships
{
    public interface IParentStudentRelationshipProcessingService
    {
        ValueTask<bool> LinkParentToStudentAsync(Guid parentId, Guid studentId);
        IQueryable<ParentStudentRelationship> RetrieveAllParentStudentRelationships();
        ValueTask<bool> IsParentOfStudentAsync(Guid parentId, Guid studentId);
        ValueTask<List<Guid>> RetrieveStudentIdsByParentIdAsync(Guid parentId);

        ValueTask<List<ParentStudentRelationship>> RetrieveRelationshipsByStudentIdsAsync(
            IEnumerable<Guid> studentIds);
    }
}
