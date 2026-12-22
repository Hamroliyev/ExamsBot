// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class InvalidAppealException : Xeption
    {
        public InvalidAppealException(string parameterName, object parameterValue)
            : base(message: $"Invalid appeal, " +
                  $"parameter name: {parameterName}, " +
                  $"parameter value: {parameterValue}.")
        { }
    }
}
