// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class LeadServiceException : Xeption
    {
        public LeadServiceException(Xeption innerException)
            : base(message: "Lead service error occurred, contact support.", innerException)
        { }
    }
}
