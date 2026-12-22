// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class AttendanceDependencyException : Xeption
    {
        public AttendanceDependencyException(Xeption innerException)
            : base(message: "Attendance dependency error occurred, contact support.", innerException)
        { }
    }
}
