// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class AlreadyExistsLeadException : Xeption
    {
        public AlreadyExistsLeadException(Exception innerException)
            : base(message: "The same lead already exists.", innerException)
        { }
    }
}
