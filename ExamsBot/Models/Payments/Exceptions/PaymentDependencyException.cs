// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class PaymentDependencyException : Xeption
    {
        public PaymentDependencyException(Xeption innerException)
            : base(message: "Payment dependency error occurred, contact support.", innerException)
        { }
    }
}
