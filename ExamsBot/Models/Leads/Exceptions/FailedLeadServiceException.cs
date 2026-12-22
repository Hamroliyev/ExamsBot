// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class FailedLeadServiceException : Xeption
    {
        public FailedLeadServiceException(Exception innerException)
            : base(message: "Failed lead service error occurred, contact support.", innerException)
        { }
    }
}
