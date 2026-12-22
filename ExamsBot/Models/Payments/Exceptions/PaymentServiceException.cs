// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class PaymentServiceException : Xeption
    {
        public PaymentServiceException(Xeption innerException)
            : base(message: "Payment service error occurred, contact support.", innerException)
        { }
    }
}
