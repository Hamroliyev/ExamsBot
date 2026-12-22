// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Globalization;
using System.Linq;

namespace ExamsBot.Services.Processings.Payments
{
    public static class PaymentAmount
    {
        private const int MaxDigits = 12;

        // Accepts "400000", "400 000", "400,000" and "400.000": the separators are thousands marks,
        // since so'm amounts are whole numbers. Zero is a valid amount; negative ones are not.
        public static bool TryParse(string text, out decimal amount)
        {
            string digits = new string((text ?? string.Empty)
                .Where(character => !char.IsWhiteSpace(character)
                    && character != ','
                    && character != '.'
                    && character != '\'')
                .ToArray());

            amount = 0;

            return digits.Length > 0
                && digits.Length <= MaxDigits
                && digits.All(char.IsAsciiDigit)
                && decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out amount);
        }
    }
}
