// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class ParentStudentRelationshipValidationException : Xeption
    {
        public ParentStudentRelationshipValidationException(Exception innerException)
            : base(message: "Invalid parent-student relationship input, fix the errors and try again.", innerException)
        { }
    }
}
