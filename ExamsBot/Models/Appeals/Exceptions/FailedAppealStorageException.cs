// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class FailedAppealStorageException : Xeption
    {
        public FailedAppealStorageException(Exception innerException)
            : base(message: "Failed appeal storage error occurred, contact support.", innerException)
        { }
    }
}
