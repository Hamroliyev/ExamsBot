// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class AppealValidationException : Xeption
    {
        public AppealValidationException(Exception innerException)
            : base(message: "Invalid appeal input, fix the errors and try again.", innerException)
        { }
    }
}
