// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class FailedParentStudentRelationshipServiceException : Xeption
    {
        public FailedParentStudentRelationshipServiceException(Exception innerException)
            : base(message: "Failed parent-student relationship service error occurred, contact support.", innerException)
        { }
    }
}
