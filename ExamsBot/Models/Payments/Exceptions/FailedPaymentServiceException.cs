// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class FailedPaymentServiceException : Xeption
    {
        public FailedPaymentServiceException(Exception innerException)
            : base(message: "Failed payment service error occurred, contact support.", innerException)
        { }
    }
}
