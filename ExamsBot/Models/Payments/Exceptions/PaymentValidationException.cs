// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class PaymentValidationException : Xeption
    {
        public PaymentValidationException(Exception innerException)
            : base(message: "Invalid payment input, fix the errors and try again.", innerException)
        { }
    }
}
