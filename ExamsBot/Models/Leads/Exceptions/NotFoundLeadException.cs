// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class NotFoundLeadException : Xeption
    {
        public NotFoundLeadException(Guid leadId)
            : base(message: $"Couldn't find lead with id: {leadId}.")
        { }
    }
}
