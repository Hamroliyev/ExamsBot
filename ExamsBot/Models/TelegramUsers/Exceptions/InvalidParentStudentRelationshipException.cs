// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class InvalidParentStudentRelationshipException : Xeption
    {
        public InvalidParentStudentRelationshipException(string parameterName, object parameterValue)
            : base(message: $"Invalid parent-student relationship, " +
                  $"parameter name: {parameterName}, " +
                  $"parameter value: {parameterValue}.")
        { }
    }
}
