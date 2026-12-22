// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class NotFoundPaymentException : Xeption
    {
        public NotFoundPaymentException(Guid paymentId)
            : base(message: $"Couldn't find payment with id: {paymentId}.")
        { }
    }
}
