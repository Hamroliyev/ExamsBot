// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.Appeals.Exceptions
{
    public class NotFoundAppealException : Xeption
    {
        public NotFoundAppealException(Guid appealId)
            : base(message: $"Couldn't find appeal with id: {appealId}.")
        { }
    }
}
