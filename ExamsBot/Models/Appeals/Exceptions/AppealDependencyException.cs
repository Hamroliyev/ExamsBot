// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class AppealDependencyException : Xeption
    {
        public AppealDependencyException(Xeption innerException)
            : base(message: "Appeal dependency error occurred, contact support.", innerException)
        { }
    }
}
