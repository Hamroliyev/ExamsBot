// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class NullAttendanceException : Xeption
    {
        public NullAttendanceException()
            : base(message: "The attendance is null.")
        { }
    }
}
