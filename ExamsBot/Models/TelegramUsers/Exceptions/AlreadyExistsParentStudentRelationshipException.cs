// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class AlreadyExistsParentStudentRelationshipException : Xeption
    {
        public AlreadyExistsParentStudentRelationshipException(Exception innerException)
            : base(message: "The same parent-student relationship already exists.", innerException)
        { }
    }
}
