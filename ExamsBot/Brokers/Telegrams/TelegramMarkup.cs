// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ExamsBot.Brokers.Telegrams
{
    /// <summary>
    /// Gives the bot's plain texts one consistent look in Telegram, by two rules:
    /// the first line of a message with several lines is its title, in bold;
    /// in a short "Label: value" line the value is in bold.
    /// The texts themselves stay plain, so nothing a person typed (a name, an appeal,
    /// an announcement) can break or forge the formatting: everything is escaped first.
    /// </summary>
    public static class TelegramMarkup
    {
        private const int MaxTitleLength = 120;

        // An optional leading icon, a short label without sentence punctuation, then the value.
        // "15:00" has no space after the colon, so times inside sentences are left alone.
        private static readonly Regex LabeledValue = new Regex(
            @"^(?<label>[^:.!?,;\n]{2,32}): (?<value>\S.{0,47})$",
            RegexOptions.Compiled);

        public static string ToHtml(string text)
        {
            string[] lines = (text ?? string.Empty).Split('\n');
            bool hasTitle = lines.Length > 1 && lines[0].Trim().Length is > 0 and <= MaxTitleLength;
            var htmlLines = new List<string>();

            for (int index = 0; index < lines.Length; index++)
            {
                string line = lines[index];

                if (index == 0 && hasTitle)
                {
                    htmlLines.Add($"<b>{Escape(line)}</b>");

                    continue;
                }

                Match match = LabeledValue.Match(line);

                htmlLines.Add(match.Success
                    ? $"{Escape(match.Groups["label"].Value)}: <b>{Escape(match.Groups["value"].Value)}</b>"
                    : Escape(line));
            }

            return string.Join("\n", htmlLines);
        }

        // The three characters Telegram's HTML mode treats specially
        private static string Escape(string text) =>
            text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
