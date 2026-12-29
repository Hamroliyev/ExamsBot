// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class FailedCenterSettingStorageException : Xeption
    {
        public FailedCenterSettingStorageException(Exception innerException)
            : base(message: "Failed center setting storage error occurred, contact support.", innerException)
        { }
    }
}
