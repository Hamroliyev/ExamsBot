// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class AlreadyExistsAttendanceException : Xeption
    {
        public AlreadyExistsAttendanceException(Exception innerException)
            : base(message: "The same attendance already exists.", innerException)
        { }
    }
}
