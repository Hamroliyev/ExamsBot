// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class NullPaymentException : Xeption
    {
        public NullPaymentException()
            : base(message: "The payment is null.")
        { }
    }
}
