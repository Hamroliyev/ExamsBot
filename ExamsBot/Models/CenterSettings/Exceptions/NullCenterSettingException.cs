// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class NullCenterSettingException : Xeption
    {
        public NullCenterSettingException()
            : base(message: "The center setting is null.")
        { }
    }
}
