// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class FailedLeadStorageException : Xeption
    {
        public FailedLeadStorageException(Exception innerException)
            : base(message: "Failed lead storage error occurred, contact support.", innerException)
        { }
    }
}
