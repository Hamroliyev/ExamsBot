// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class ParentStudentRelationshipDependencyException : Xeption
    {
        public ParentStudentRelationshipDependencyException(Xeption innerException)
            : base(message: "ParentStudentRelationship dependency error occurred, contact support.", innerException)
        { }
    }
}
