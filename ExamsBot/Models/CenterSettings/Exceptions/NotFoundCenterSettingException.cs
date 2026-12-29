// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class NotFoundCenterSettingException : Xeption
    {
        public NotFoundCenterSettingException(Guid centerSettingId)
            : base(message: $"Couldn't find center setting with id: {centerSettingId}.")
        { }
    }
}
