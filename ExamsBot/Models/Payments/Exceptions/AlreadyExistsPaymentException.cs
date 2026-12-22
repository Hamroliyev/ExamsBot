// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Payments.Exceptions
{
    public class AlreadyExistsPaymentException : Xeption
    {
        public AlreadyExistsPaymentException(Exception innerException)
            : base(message: "The same payment already exists.", innerException)
        { }
    }
}
