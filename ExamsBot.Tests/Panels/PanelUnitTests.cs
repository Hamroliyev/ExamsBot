// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Text;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Pages;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Processings.Payments;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    public class PanelUnitTests
    {
        private sealed class FakeClock : IDateTimeBroker
        {
            public DateTimeOffset Now { get; set; } = new DateTimeOffset(2026, 12, 22, 10, 0, 0, TimeSpan.Zero);
            public DateTimeOffset GetCurrentDateTime() => Now;
        }

        [Fact]
        public void ShouldRedeemLoginCodeOnceWithinItsLifetime()
        {
            var clock = new FakeClock();
            var service = new LoginCodeService(clock);
            Guid adminId = Guid.NewGuid();
            string code = service.IssueCode(adminId);

            clock.Now += LoginCodeService.CodeLifetime - TimeSpan.FromSeconds(1);

            Assert.Equal(LoginCodeResult.Success, service.RedeemCode($" {code} ", "client", out Guid redeemedId));
            Assert.Equal(adminId, redeemedId);
            Assert.Equal(LoginCodeResult.Invalid, service.RedeemCode(code, "client", out Guid _));
        }

        [Fact]
        public void ShouldRefuseExpiredLoginCode()
        {
            var clock = new FakeClock();
            var service = new LoginCodeService(clock);
            string code = service.IssueCode(Guid.NewGuid());

            clock.Now += LoginCodeService.CodeLifetime;

            Assert.Equal(LoginCodeResult.Invalid, service.RedeemCode(code, "client", out Guid _));
        }

        [Fact]
        public void ShouldCancelEarlierLoginCodeWhenNewOneIsIssued()
        {
            var service = new LoginCodeService(new FakeClock());
            Guid adminId = Guid.NewGuid();
            string firstCode = service.IssueCode(adminId);
            string secondCode = service.IssueCode(adminId);

            Assert.Equal(LoginCodeResult.Invalid, service.RedeemCode(firstCode, "client", out Guid _));
            Assert.Equal(LoginCodeResult.Success, service.RedeemCode(secondCode, "client", out Guid _));
        }

        [Fact]
        public void ShouldBlockGuessingClientOnlyAndOnlyForAWhile()
        {
            var clock = new FakeClock();
            var service = new LoginCodeService(clock);
            string code = service.IssueCode(Guid.NewGuid());

            for (int attempt = 0; attempt < LoginCodeService.MaxFailedAttempts; attempt++)
            {
                Assert.Equal(LoginCodeResult.Invalid, service.RedeemCode("00000000", "guesser", out Guid _));
            }

            Assert.Equal(LoginCodeResult.Blocked, service.RedeemCode(code, "guesser", out Guid _));

            // Being blocked did not use the code up, and other clients are not affected
            string otherCode = service.IssueCode(Guid.NewGuid());
            Assert.Equal(LoginCodeResult.Success, service.RedeemCode(otherCode, "someone else", out Guid _));

            clock.Now += LoginCodeService.BlockDuration;
            string freshCode = service.IssueCode(Guid.NewGuid());
            Assert.Equal(LoginCodeResult.Success, service.RedeemCode(freshCode, "guesser", out Guid _));
        }

        [Theory]
        [InlineData("400000", 400000)]
        [InlineData("400 000", 400000)]
        [InlineData("400,000", 400000)]
        [InlineData("400.000", 400000)]
        [InlineData(" 1 250 000 ", 1250000)]
        [InlineData("0", 0)]
        public void ShouldParsePaymentAmount(string text, int expected)
        {
            Assert.True(PaymentAmount.TryParse(text, out decimal amount));
            Assert.Equal(expected, amount);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("-5000")]
        [InlineData("400k")]
        [InlineData("1234567890123")]
        public void ShouldRejectInvalidPaymentAmount(string text)
        {
            Assert.False(PaymentAmount.TryParse(text, out decimal _));
        }

        [Fact]
        public void ShouldWriteCsvThatExcelReadsSafely()
        {
            var csv = new CsvFile("Ism", "Summa", "Izoh");
            csv.AddRow("Ali; Vali", 400000.50m, "u \"zo'r\" dedi");
            csv.AddRow("=HYPERLINK(\"http://evil\")", 5, null);
            csv.AddRow("+998901234567", -3, "ikki\nqator");

            byte[] bytes = csv.ToBytes();
            string text = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);

            // Starts with the UTF-8 byte order mark, so Excel does not garble Uzbek letters
            Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);

            string[] lines = text.Split(Environment.NewLine);
            Assert.Equal("Ism;Summa;Izoh", lines[0]);
            Assert.Equal("\"Ali; Vali\";400000.5;\"u \"\"zo'r\"\" dedi\"", lines[1]);

            // Text that Excel would run as a formula is defused; real numbers are left alone
            Assert.Equal("\"'=HYPERLINK(\"\"http://evil\"\")\";5;", lines[2]);
            Assert.StartsWith("'+998901234567;-3;", lines[3]);
        }
    }
}
