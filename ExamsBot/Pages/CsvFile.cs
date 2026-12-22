// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace ExamsBot.Pages
{
    /// <summary>
    /// Builds a CSV file that Excel opens correctly: UTF-8 with a byte order mark,
    /// and semicolons between columns (what Excel expects in Uzbek and Russian regional settings).
    /// </summary>
    public class CsvFile
    {
        public const string ContentType = "text/csv";
        private const char Separator = ';';

        private readonly StringBuilder content = new StringBuilder();

        public CsvFile(params string[] headers)
        {
            AddRow(headers.Cast<object>().ToArray());
        }

        public void AddRow(params object[] values) =>
            this.content.AppendLine(string.Join(Separator, values.Select(Escape)));

        public byte[] ToBytes() =>
            Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(this.content.ToString()))
                .ToArray();

        private static string Escape(object value)
        {
            string text = value switch
            {
                null => string.Empty,

                // Without trailing zeros: 400000, not 400000.00
                decimal number => number.ToString("0.##", CultureInfo.InvariantCulture),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString()
            };

            // A cell starting with one of these would be run by Excel as a formula.
            // Names and other free text come from Telegram users, so they are defused.
            if (value is string && text.Length > 0 && "=+-@\t\r".Contains(text[0]))
            {
                text = "'" + text;
            }

            bool needsQuotes = text.Contains(Separator)
                || text.Contains('"')
                || text.Contains('\n')
                || text.Contains('\r');

            return needsQuotes ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
        }
    }
}
