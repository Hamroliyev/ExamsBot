// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Leads.Exceptions
{
    public class NullLeadException : Xeption
    {
        public NullLeadException()
            : base(message: "The lead is null.")
        { }
    }
}
