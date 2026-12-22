// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class FailedAttendanceServiceException : Xeption
    {
        public FailedAttendanceServiceException(Exception innerException)
            : base(message: "Failed attendance service error occurred, contact support.", innerException)
        { }
    }
}
