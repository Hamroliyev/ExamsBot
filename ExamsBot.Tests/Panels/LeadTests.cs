// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Tests.Flows;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    public class LeadTests
    {
        private const long Sardor = 3003;
        private const long Parent = 5005;
        private const string Interest = "Matematika, 9-sinf, kechki guruh";

        [Fact]
        public async Task ShouldTakeEnrollmentRequestInBotAndTellAdmins()
        {
            using var factory = new PanelFactory();
            await factory.RegisterAsync(PanelFactory.Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await factory.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            // Students and parents have the button; staff do not
            Assert.Contains(BotTexts.EnrollButton, ButtonLabels((await factory.SendTextAsync(Sardor, BotTexts.MoreButton)).Single()));
            Assert.Contains(BotTexts.EnrollButton, ButtonLabels((await factory.SendTextAsync(Parent, BotTexts.MoreButton)).Single()));

            List<SentMessage> replies = await factory.SendTextAsync(PanelFactory.Admin, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.UnknownCommand, replies.Single().Text);

            // The request only asks what they want to study: name and phone are already known
            replies = await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.AskLeadInterest, replies.Single().Text);

            replies = await factory.SendTextAsync(Sardor, new string('x', 501));
            Assert.Equal(BotTexts.LeadInterestTooLong, replies.Single().Text);

            replies = await factory.SendTextAsync(Sardor, Interest);
            Assert.Contains(replies, m => m.ChatId == Sardor && m.Text == BotTexts.LeadCreated);

            SentMessage notification = Assert.Single(replies, m => m.ChatId == PanelFactory.Admin);
            Assert.Contains("Sardor Studentov (o'quvchi)", notification.Text);
            Assert.Contains("+998903000003", notification.Text);
            Assert.Contains(Interest, notification.Text);

            // A second request while the first is still open would only be a duplicate
            replies = await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.LeadAlreadyOpen, replies.Single().Text);

            // ...but it does not stop someone else
            replies = await factory.SendTextAsync(Parent, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.AskLeadInterest, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldSendAnonymousVisitorOfLeadsToSignIn()
        {
            using var factory = new PanelFactory();
            PanelClient client = factory.CreatePanelClient(followRedirects: false);

            foreach (string url in new[] { "/leads", "/leads?handler=Csv" })
            {
                HttpResponseMessage response = await client.GetResponseAsync(url);

                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
                Assert.StartsWith("/login", response.Headers.Location.PathAndQuery);
            }
        }

        [Fact]
        public async Task ShouldManageLeadsInPanel()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");

            Assert.Contains("Lid yo'q.", await client.GetAsync("/leads"));

            // A lead typed in by the admin needs a name and a phone number
            string page = await client.PostFormAsync(
                "/leads",
                "/leads?handler=Add",
                ("fullName", "Vali Qo'ng'iroqov"),
                ("phoneNumber", " "));

            Assert.Contains("Lidni qo'shib bo'lmadi", page);
            Assert.Contains("Lid yo'q.", page);

            page = await client.PostFormAsync(
                "/leads",
                "/leads?handler=Add",
                ("fullName", "Vali Qo'ng'iroqov"),
                ("phoneNumber", "+998907777777"),
                ("interest", "Ingliz tili"));

            Assert.Contains("Lid qo'shildi", page);
            Assert.Contains("Vali Qo'ng'iroqov", page);
            Assert.Contains("Qo'lda kiritilgan", page);

            // A request left in the bot lands in the same list
            await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            await factory.SendTextAsync(Sardor, Interest);

            page = await client.GetAsync("/leads?status=New");
            Assert.Contains("Sardor Studentov", page);
            Assert.Contains("+998903000003", page);
            Assert.Contains(Interest, page);
            Assert.Contains("Jami: 2", page);

            Assert.Matches(@"Yangi lidlar\s*</div>\s*<div class=""value"">2<", await client.GetAsync("/"));

            // The admin records the call: status and a note
            string leadId = Regex.Match(
                page,
                @"Sardor Studentov</td>[\s\S]*?name=""leadId"" value=""([0-9a-f-]{36})""").Groups[1].Value;

            Assert.NotEqual(string.Empty, leadId);

            page = await client.PostFormAsync(
                "/leads",
                "/leads?handler=Update",
                ("leadId", leadId),
                ("newStatus", "Contacted"),
                ("note", "Ertaga qo'ng'iroq qilamiz"));

            Assert.Contains("Lid saqlandi", page);

            page = await client.GetAsync("/leads?status=Contacted");
            Assert.Contains("Sardor Studentov", page);
            Assert.Contains("Ertaga qo'ng'iroq qilamiz", page);
            Assert.Contains("Oxirgi o'zgartirgan: Aziz Adminov", page);
            Assert.DoesNotContain("Vali Qo'ng'iroqov", page);

            page = await client.GetAsync("/leads?status=New");
            Assert.DoesNotContain("Sardor Studentov", page);
            Assert.Contains("Vali Qo'ng'iroqov", page);

            // CSV follows the chosen tab
            HttpResponseMessage csvResponse = await client.GetResponseAsync("/leads?handler=Csv&status=Contacted");
            Assert.Equal("text/csv", csvResponse.Content.Headers.ContentType.MediaType);
            string csv = Encoding.UTF8.GetString(await csvResponse.Content.ReadAsByteArrayAsync());
            Assert.Contains("Vaqti;Ism-familiya;Telefon;Nimaga qiziqadi;Manba;Holati;Izoh", csv);
            Assert.Contains($";Sardor Studentov;'+998903000003;{Interest};Bot;Bog'lanildi;Ertaga qo'ng'iroq qilamiz", csv);
            Assert.DoesNotContain("Vali", csv);

            // While the lead is open the student cannot send another; once it is closed, they can
            List<SentMessage> replies = await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.LeadAlreadyOpen, replies.Single().Text);

            await client.PostFormAsync(
                "/leads",
                "/leads?handler=Update",
                ("leadId", leadId),
                ("newStatus", "Enrolled"),
                ("note", "Ertaga qo'ng'iroq qilamiz"));

            replies = await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            Assert.Equal(BotTexts.AskLeadInterest, replies.Single().Text);

            // An unknown lead or a made-up status is refused
            page = await client.PostFormAsync(
                "/leads",
                "/leads?handler=Update",
                ("leadId", Guid.NewGuid().ToString()),
                ("newStatus", "Contacted"));

            Assert.Contains("Lidni saqlab bo'lmadi", page);

            page = await client.PostFormAsync(
                "/leads",
                "/leads?handler=Update",
                ("leadId", leadId),
                ("newStatus", "99"));

            Assert.Contains("Lidni saqlab bo'lmadi", page);

            // ...and changes nothing: the lead keeps its status and its note
            page = await client.GetAsync("/leads?status=Enrolled");
            Assert.Contains("Sardor Studentov", page);
            Assert.Contains("Ertaga qo'ng'iroq qilamiz", page);
        }

        private static List<string> ButtonLabels(SentMessage message)
        {
            var keyboard = Assert.IsType<ReplyKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.Keyboard.SelectMany(row => row).Select(button => button.Text).ToList();
        }
    }
}
