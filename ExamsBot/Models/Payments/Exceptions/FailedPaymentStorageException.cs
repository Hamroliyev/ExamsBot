// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class FailedPaymentStorageException : Xeption
    {
        public FailedPaymentStorageException(Exception innerException)
            : base(message: "Failed payment storage error occurred, contact support.", innerException)
        { }
    }
}
