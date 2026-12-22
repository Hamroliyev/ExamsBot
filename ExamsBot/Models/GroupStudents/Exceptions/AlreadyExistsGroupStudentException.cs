// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class AlreadyExistsGroupStudentException : Xeption
    {
        public AlreadyExistsGroupStudentException(Exception innerException)
            : base(message: "The same group student already exists.", innerException)
        { }
    }
}
