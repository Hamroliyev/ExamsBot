// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class NotFoundGroupStudentException : Xeption
    {
        public NotFoundGroupStudentException(Guid groupStudentId)
            : base(message: $"Couldn't find group student with id: {groupStudentId}.")
        { }
    }
}
