// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class InvalidPaymentException : Xeption
    {
        public InvalidPaymentException(string parameterName, object parameterValue)
            : base(message: $"Invalid payment, " +
                  $"parameter name: {parameterName}, " +
                  $"parameter value: {parameterValue}.")
        { }
    }
}
