// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class AttendanceServiceException : Xeption
    {
        public AttendanceServiceException(Xeption innerException)
            : base(message: "Attendance service error occurred, contact support.", innerException)
        { }
    }
}
