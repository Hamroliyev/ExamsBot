// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.ParentStudentRelationships;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.ParentStudentRelationships
{
    public class ParentStudentRelationshipProcessingService : IParentStudentRelationshipProcessingService
    {
        private readonly IParentStudentRelationshipService parentStudentRelationshipService;

        public ParentStudentRelationshipProcessingService(
            IParentStudentRelationshipService parentStudentRelationshipService)
        {
            this.parentStudentRelationshipService = parentStudentRelationshipService;
        }

        // Returns false when the parent is already linked to this student.
        public async ValueTask<bool> LinkParentToStudentAsync(Guid parentId, Guid studentId)
        {
            if (await IsParentOfStudentAsync(parentId, studentId))
            {
                return false;
            }

            DateTime now = DateTime.UtcNow;

            await this.parentStudentRelationshipService.AddParentStudentRelationshipAsync(
                new ParentStudentRelationship
                {
                    ParentStudentRelationshipId = Guid.NewGuid(),
                    ParentId = parentId,
                    StudentId = studentId,

                    // The link code comes from the student's own account, which verifies the link
                    IsVerified = true,
                    VerifiedAt = now,
                    CreatedAt = now
                });

            return true;
        }

        public IQueryable<ParentStudentRelationship> RetrieveAllParentStudentRelationships() =>
            this.parentStudentRelationshipService.RetrieveAllParentStudentRelationships();

        public async ValueTask<bool> IsParentOfStudentAsync(Guid parentId, Guid studentId) =>
            await this.parentStudentRelationshipService.RetrieveAllParentStudentRelationships()
                .AnyAsync(relationship =>
                    relationship.ParentId == parentId && relationship.StudentId == studentId);

        public async ValueTask<List<Guid>> RetrieveStudentIdsByParentIdAsync(Guid parentId) =>
            await this.parentStudentRelationshipService.RetrieveAllParentStudentRelationships()
                .Where(relationship => relationship.ParentId == parentId)
                .Select(relationship => relationship.StudentId)
                .ToListAsync();

        public async ValueTask<List<ParentStudentRelationship>> RetrieveRelationshipsByStudentIdsAsync(
            IEnumerable<Guid> studentIds)
        {
            List<Guid> ids = studentIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<ParentStudentRelationship>();
            }

            return await this.parentStudentRelationshipService.RetrieveAllParentStudentRelationships()
                .Where(relationship => ids.Contains(relationship.StudentId))
                .ToListAsync();
        }
    }
}
