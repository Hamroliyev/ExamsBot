// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Models.TelegramUsers.Exceptions;

namespace ExamsBot.Services.Foundations.ParentStudentRelationships
{
    public partial class ParentStudentRelationshipService
    {
        private void ValidateParentStudentRelationshipOnAdd(
            ParentStudentRelationship parentStudentRelationship)
        {
            ValidateParentStudentRelationshipIsNotNull(parentStudentRelationship);

            ValidateParentStudentRelationshipId(
                parentStudentRelationship.ParentStudentRelationshipId);

            ValidateParentStudentRelationshipFields(parentStudentRelationship);

            if (IsDateNotRecent(parentStudentRelationship.CreatedAt))
            {
                throw new InvalidParentStudentRelationshipException(
                    parameterName: nameof(ParentStudentRelationship.CreatedAt),
                    parameterValue: parentStudentRelationship.CreatedAt);
            }
        }

        private static void ValidateParentStudentRelationshipOnModify(
            ParentStudentRelationship parentStudentRelationship)
        {
            ValidateParentStudentRelationshipIsNotNull(parentStudentRelationship);

            ValidateParentStudentRelationshipId(
                parentStudentRelationship.ParentStudentRelationshipId);

            ValidateParentStudentRelationshipFields(parentStudentRelationship);
        }

        private static void ValidateParentStudentRelationshipFields(
            ParentStudentRelationship parentStudentRelationship)
        {
            if (parentStudentRelationship.ParentId == default)
            {
                throw new InvalidParentStudentRelationshipException(
                    parameterName: nameof(ParentStudentRelationship.ParentId),
                    parameterValue: parentStudentRelationship.ParentId);
            }

            if (parentStudentRelationship.StudentId == default ||
                parentStudentRelationship.StudentId == parentStudentRelationship.ParentId)
            {
                throw new InvalidParentStudentRelationshipException(
                    parameterName: nameof(ParentStudentRelationship.StudentId),
                    parameterValue: parentStudentRelationship.StudentId);
            }

            if (parentStudentRelationship.CreatedAt == default)
            {
                throw new InvalidParentStudentRelationshipException(
                    parameterName: nameof(ParentStudentRelationship.CreatedAt),
                    parameterValue: parentStudentRelationship.CreatedAt);
            }
        }

        private static void ValidateParentStudentRelationshipId(Guid parentStudentRelationshipId)
        {
            if (parentStudentRelationshipId == default)
            {
                throw new InvalidParentStudentRelationshipException(
                    parameterName: nameof(ParentStudentRelationship.ParentStudentRelationshipId),
                    parameterValue: parentStudentRelationshipId);
            }
        }

        private static void ValidateParentStudentRelationshipIsNotNull(
            ParentStudentRelationship parentStudentRelationship)
        {
            if (parentStudentRelationship is null)
            {
                throw new NullParentStudentRelationshipException();
            }
        }

        private static void ValidateStorageParentStudentRelationship(
            ParentStudentRelationship storageParentStudentRelationship,
            Guid parentStudentRelationshipId)
        {
            if (storageParentStudentRelationship is null)
            {
                throw new NotFoundParentStudentRelationshipException(parentStudentRelationshipId);
            }
        }

        private bool IsDateNotRecent(DateTime date)
        {
            DateTimeOffset currentDateTime =
                this.dateTimeBroker.GetCurrentDateTime();

            TimeSpan timeDifference = currentDateTime.Subtract(date);
            TimeSpan oneMinute = TimeSpan.FromMinutes(1);

            return timeDifference.Duration() > oneMinute;
        }
    }
}
