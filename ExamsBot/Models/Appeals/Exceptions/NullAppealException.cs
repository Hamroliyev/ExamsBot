// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class NullAppealException : Xeption
    {
        public NullAppealException()
            : base(message: "The appeal is null.")
        { }
    }
}
