// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Groups.Exceptions
{
    public class NullGroupException : Xeption
    {
        public NullGroupException()
            : base(message: "The group is null.")
        { }
    }
}
