// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Brokers.Telegrams;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;
using Xunit;

namespace ExamsBot.Tests.Brokers
{
    public class TelegramMarkupTests
    {
        [Fact]
        public void ShouldMakeFirstLineOfSeveralTheTitle()
        {
            string html = TelegramMarkup.ToHtml("✅ To'lov qayd qilindi\n\nRahmat.");

            Assert.Equal("<b>✅ To'lov qayd qilindi</b>\n\nRahmat.", html);
        }

        [Theory]
        [InlineData("Bekor qilindi.")]
        [InlineData("Tushunmadim. Iltimos, menyudagi tugmalardan foydalaning 👇")]
        public void ShouldLeaveOneLineMessagePlain(string text)
        {
            Assert.Equal(text, TelegramMarkup.ToHtml(text));
        }

        [Fact]
        public void ShouldEmphasizeValuesOfShortLabeledLines()
        {
            string html = TelegramMarkup.ToHtml(
                "📝 Algebra\nTest kodi: 123456\nTopshirganlar: 2 / 2\n⏰ Muddat: 29.12.2026 23:59");

            Assert.Equal(
                "<b>📝 Algebra</b>\n" +
                "Test kodi: <b>123456</b>\n" +
                "Topshirganlar: <b>2 / 2</b>\n" +
                "⏰ Muddat: <b>29.12.2026 23:59</b>",
                html);
        }

        [Theory]
        [InlineData("Ertaga dars 15:00 da boshlanadi.")]                          // a time, not a label
        [InlineData("Salom, bir gap: ertaga kelmayman.")]                         // a sentence
        [InlineData("1. Sardor Studentov — 400 000 so'm · 📞 +998903000003")]     // a list row
        [InlineData("Havola: https://t.me/penguin_academy_bot?start=g_123456789")] // too long to be a figure
        public void ShouldNotEmphasizeOrdinarySentences(string line)
        {
            string html = TelegramMarkup.ToHtml("Sarlavha\n" + line);

            Assert.Equal("<b>Sarlavha</b>\n" + line.Replace("&", "&amp;"), html);
        }

        [Fact]
        public void ShouldEscapeWhatPeopleTypedSoItCannotBreakOrForgeFormatting()
        {
            // A group name, an appeal's text and a student's name are all typed by people
            string html = TelegramMarkup.ToHtml(
                "📢 E'lon — <b>9-A</b> & do'stlar\n\nIsm: <a href=\"http://x\">Ali</a>\n2 < 3 > 1");

            Assert.Equal(
                "<b>📢 E'lon — &lt;b&gt;9-A&lt;/b&gt; &amp; do'stlar</b>\n\n" +
                "Ism: <b>&lt;a href=\"http://x\"&gt;Ali&lt;/a&gt;</b>\n" +
                "2 &lt; 3 &gt; 1",
                html);
        }

        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("\nIkkinchi qator", "\nIkkinchi qator")]
        public void ShouldCopeWithEmptyTexts(string text, string expected)
        {
            Assert.Equal(expected, TelegramMarkup.ToHtml(text));
        }

        [Fact]
        public void ShouldNotBoldAVeryLongFirstLine()
        {
            string longLine = new string('a', 121);

            Assert.Equal(longLine + "\nikkinchi", TelegramMarkup.ToHtml(longLine + "\nikkinchi"));
        }

        [Fact]
        public void ShouldFormatRealBotCardsAsTitleAndFigures()
        {
            string result = TelegramMarkup.ToHtml(BotTexts.SubmissionAccepted("Algebra", 18, 20, 90));
            Assert.StartsWith("<b>✅ Javoblaringiz qabul qilindi</b>\n\nAlgebra\n", result);
            Assert.Contains("To'g'ri javoblar: <b>18 / 20</b>\n", result);
            Assert.Contains("Natija: <b>90%</b>\n", result);

            string payment = TelegramMarkup.ToHtml(
                BotTexts.PaymentReceivedNotification("9-A", new DateTime(2026, 12, 1), 150000, 250000));

            Assert.StartsWith("<b>✅ To'lovingiz qabul qilindi</b>", payment);
            Assert.Contains("Summa: <b>150 000 so'm</b>", payment);
            Assert.Contains("❗ Qolgan qarz: <b>250 000 so'm</b>", payment);

            // Free text a person wrote stays as written, after the card's own lines
            string appeal = TelegramMarkup.ToHtml(BotTexts.AppealCard(
                number: 7,
                authorName: "Sardor Studentov",
                authorRole: TelegramUserRole.Student,
                authorPhoneNumber: "+998903000003",
                recipientName: "Administratsiya",
                createdAtUtc: new DateTime(2026, 12, 29, 7, 0, 0),
                status: AppealStatus.Open,
                text: "Dars jadvali qachon o'zgaradi? <tez>",
                answerText: null));

            Assert.StartsWith("<b>📨 Murojaat №7</b>\nSardor Studentov (o'quvchi)\n", appeal);
            Assert.Contains("Kimga: <b>Administratsiya</b>", appeal);
            Assert.EndsWith("\n\nDars jadvali qachon o'zgaradi? &lt;tez&gt;", appeal);
        }
    }
}
