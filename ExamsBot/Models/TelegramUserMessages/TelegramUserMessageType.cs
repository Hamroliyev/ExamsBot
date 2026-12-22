// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

namespace ExamsBot.Models.TelegramUserMessages
{
    public enum TelegramUserMessageType
    {
        Text = 0,
        Command = 1,
        Contact = 2,
        Document = 3,
        Photo = 4,
        Callback = 5, // Inline button press; MessageText holds the callback data
        Unknown = 99
    }
}