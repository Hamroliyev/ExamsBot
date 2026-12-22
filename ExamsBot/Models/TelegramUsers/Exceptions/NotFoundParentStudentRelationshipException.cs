// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class NotFoundParentStudentRelationshipException : Xeption
    {
        public NotFoundParentStudentRelationshipException(Guid parentStudentRelationshipId)
            : base(message: $"Couldn't find parent-student relationship with id: {parentStudentRelationshipId}.")
        { }
    }
}
