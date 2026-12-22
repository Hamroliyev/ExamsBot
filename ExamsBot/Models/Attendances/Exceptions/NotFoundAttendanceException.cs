// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class NotFoundAttendanceException : Xeption
    {
        public NotFoundAttendanceException(Guid attendanceId)
            : base(message: $"Couldn't find attendance with id: {attendanceId}.")
        { }
    }
}
