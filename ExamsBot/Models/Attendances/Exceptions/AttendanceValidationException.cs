// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Attendances.Exceptions
{
    public class AttendanceValidationException : Xeption
    {
        public AttendanceValidationException(Exception innerException)
            : base(message: "Invalid attendance input, fix the errors and try again.", innerException)
        { }
    }
}
