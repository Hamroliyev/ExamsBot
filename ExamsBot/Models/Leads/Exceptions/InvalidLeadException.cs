// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class InvalidLeadException : Xeption
    {
        public InvalidLeadException(string parameterName, object parameterValue)
            : base(message: $"Invalid lead, " +
                  $"parameter name: {parameterName}, " +
                  $"parameter value: {parameterValue}.")
        { }
    }
}
