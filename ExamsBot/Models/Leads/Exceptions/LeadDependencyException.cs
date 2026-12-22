// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class LeadDependencyException : Xeption
    {
        public LeadDependencyException(Xeption innerException)
            : base(message: "Lead dependency error occurred, contact support.", innerException)
        { }
    }
}
