// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class LeadValidationException : Xeption
    {
        public LeadValidationException(Exception innerException)
            : base(message: "Invalid lead input, fix the errors and try again.", innerException)
        { }
    }
}
