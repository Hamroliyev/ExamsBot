// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class ParentStudentRelationshipServiceException : Xeption
    {
        public ParentStudentRelationshipServiceException(Xeption innerException)
            : base(message: "ParentStudentRelationship service error occurred, contact support.", innerException)
        { }
    }
}
