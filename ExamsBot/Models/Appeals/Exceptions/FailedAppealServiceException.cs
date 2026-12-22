// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class FailedAppealServiceException : Xeption
    {
        public FailedAppealServiceException(Exception innerException)
            : base(message: "Failed appeal service error occurred, contact support.", innerException)
        { }
    }
}
