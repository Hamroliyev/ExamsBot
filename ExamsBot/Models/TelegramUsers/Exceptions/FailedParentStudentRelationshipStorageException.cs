// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class FailedParentStudentRelationshipStorageException : Xeption
    {
        public FailedParentStudentRelationshipStorageException(Exception innerException)
            : base(message: "Failed parent-student relationship storage error occurred, contact support.", innerException)
        { }
    }
}
