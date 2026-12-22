// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class AppealServiceException : Xeption
    {
        public AppealServiceException(Xeption innerException)
            : base(message: "Appeal service error occurred, contact support.", innerException)
        { }
    }
}
