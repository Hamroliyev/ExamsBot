// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class AlreadyExistsAppealException : Xeption
    {
        public AlreadyExistsAppealException(Exception innerException)
            : base(message: "The same appeal already exists.", innerException)
        { }
    }
}
