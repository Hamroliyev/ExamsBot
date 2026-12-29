// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Processings.Exams;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    /// <summary>
    /// Every text the bot shows to users, in one place.
    /// </summary>
    public static class BotTexts
    {
        public const string CenterName = "Penguin Education";

        // Menu buttons
        public const string SubmitAnswersButton = "✍️ Javob yuborish";
        public const string MyResultsButton = "📊 Natijalarim";
        public const string JoinGroupButton = "👥 Guruhga qo'shilish";
        public const string CreateExamButton = "➕ Test yaratish";
        public const string MyExamsButton = "📋 Testlarim";
        public const string MyGroupsButton = "👥 Guruhlarim";
        public const string CreateGroupButton = "➕ Guruh yaratish";
        public const string AssignTeacherButton = "👩‍🏫 O'qituvchi tayinlash";
        public const string StatisticsButton = "📈 Statistika";
        public const string ParentCodeButton = "🔑 Ota-ona kodi";
        public const string MyChildrenButton = "👨‍👩‍👧 Farzandlarim";
        public const string AddChildButton = "➕ Farzand qo'shish";
        public const string RoleStudentButton = "🎓 Men o'quvchiman";
        public const string RoleParentButton = "👨‍👩‍👧 Men ota-onaman";
        public const string WriteAppealButton = "✉️ Murojaat yozish";
        public const string MyAppealsButton = "📬 Murojaatlarim";
        public const string AppealsInboxButton = "📨 Murojaatlar";
        public const string AttendanceButton = "📅 Davomat";
        public const string MyAttendanceButton = "📅 Davomatim";
        public const string PaymentsButton = "💰 To'lovlar";
        public const string MyPaymentsButton = "💰 To'lovlarim";
        public const string WebPanelButton = "🖥 Veb-panel";
        public const string AnnouncementButton = "📢 E'lon";
        public const string EnrollButton = "📝 Kursga yozilish";
        public const string MoreButton = "☰ Boshqa";
        public const string BackToMainButton = "⬅️ Asosiy menyu";
        public const string HelpButton = "❓ Yordam";
        public const string ConfirmNameButton = "✅ Ha, to'g'ri";
        public const string ContactButton = "ℹ️ Aloqa";
        public const string CancelButton = "❌ Bekor qilish";
        public const string SharePhoneButton = "📱 Telefon raqamni yuborish";

        // Inline buttons
        public const string NoGroupButton = "Guruhsiz (faqat kod orqali)";
        public const string ExamResultsButton = "📊 Natijalar";
        public const string CloseExamButton = "🔒 Testni yopish";
        public const string NonSubmittersButton = "⏳ Topshirmaganlar";
        public const string ExamDeadlineButton = "⏰ Muddat belgilash";
        public const string RenameGroupButton = "✏️ Nomini o'zgartirish";
        public const string RemoveStudentButton = "➖ O'quvchini chiqarish";
        public const string YesterdayLessonButton = "⬅️ Kechagi darsni belgilash";
        public const string AllGroupsButton = "📣 Barcha guruhlarim";

        // Deadline choices
        public const string DeadlineInOneHour = "1 soatdan keyin";
        public const string DeadlineInThreeHours = "3 soatdan keyin";
        public const string DeadlineTodayEvening = "Bugun 23:59 gacha";
        public const string DeadlineTomorrowEvening = "Ertaga 23:59 gacha";
        public const string DeadlineInThreeDays = "3 kundan keyin 23:59 gacha";
        public const string NoDeadline = "Muddatsiz";
        public const string QuestionAnalysisButton = "📈 Savollar tahlili";
        public const string CommentResultButton = "💬 Izoh yozish";
        public const string RemindNonSubmittersButton = "🔔 Eslatma yuborish";
        public const string RefreshButton = "🔄 Yangilash";
        public const string SaveAttendanceButton = "💾 Saqlash";
        public const string AddPaymentButton = "➕ To'lov qo'shish";
        public const string DebtorsButton = "📋 Qarzdorlar";
        public const string MonthlyReportButton = "📊 Oylik hisobot";
        public const string SendRemindersButton = "🔔 Qarzdorlarga eslatma yuborish";
        public const string SetGroupFeeButton = "💵 Oylik to'lovni belgilash";
        public const string ConfirmAnswersButton = "✅ Tasdiqlash";
        public const string EditAnswersButton = "✏️ Qayta kiritish";
        public const string AdministrationButton = "🏢 Administratsiya";
        public const string AnswerAppealButton = "✍️ Javob berish";
        public const string CloseAppealButton = "🔒 Javobsiz yopish";

        // Registration
        public const string Welcome =
            CenterName + " botiga xush kelibsiz! 👋\n\n" +
            "Ro'yxatdan o'tish uchun pastdagi «" + SharePhoneButton + "» tugmasini bosing.";

        public const string AskFullName =
            "Rahmat! Endi ism va familiyangizni yuboring.\n\nMasalan: Ali Valiyev";

        public static string AskNameConfirmation(string telegramName) =>
            $"Rahmat! Ism-familiyangiz «{telegramName}»mi?\n\n" +
            $"To'g'ri bo'lsa «{ConfirmNameButton}» tugmasini bosing. " +
            "Aks holda to'g'risini yozib yuboring, masalan: Ali Valiyev";

        public const string AskRole = "Kim sifatida ro'yxatdan o'tasiz? Pastdagi tugmalardan birini tanlang 👇";

        public static string ParentRegistrationCompleted(string firstName) =>
            $"Ro'yxatdan o'tdingiz, {firstName}! ✅\n\n" +
            $"Farzandingizni ulash uchun «{AddChildButton}» tugmasini bosing. " +
            $"Kodni farzandingiz botdagi «{ParentCodeButton}» tugmasi orqali oladi.";

        public static string RegistrationCompleted(string firstName) =>
            $"Ro'yxatdan o'tdingiz, {firstName}! ✅\n\nKerakli bo'limni menyudan tanlang 👇";

        // General
        public const string MenuTitle = CenterName + "\n\nKerakli bo'limni tanlang 👇";
        public const string MoreMenuTitle = "Qo'shimcha bo'limlar 👇";

        // What people see in the bot's profile and in the "/" menu
        public const string BotDescription =
            CenterName + " o'quv markazining rasmiy boti.\n\n" +
            "• O'quvchilar test javoblarini yuboradi va natijasini darhol biladi\n" +
            "• Ota-onalar farzandining natijalari, davomati va to'lovlarini kuzatadi\n" +
            "• Savol bo'lsa, o'qituvchi yoki administratsiyaga murojaat yozish mumkin\n\n" +
            "Boshlash uchun «Start» tugmasini bosing.";

        public const string BotShortDescription =
            CenterName + ": test natijalari, davomat, to'lovlar va murojaatlar.";

        public const string StartCommandDescription = "Asosiy menyu";
        public const string HelpCommandDescription = "Yordam";
        public const string CancelCommandDescription = "Bekor qilish";

        public static string LinkIsForOtherRole(TelegramUserRole linkRole) =>
            linkRole == TelegramUserRole.Parent
                ? "Bu havola ota-onalar uchun. Sizning hisobingiz boshqa rolda ro'yxatdan o'tgan."
                : "Bu havola o'quvchilar uchun. Sizning hisobingiz boshqa rolda ro'yxatdan o'tgan.";

        public static string Help(TelegramUserRole role) => role switch
        {
            TelegramUserRole.Student =>
                "❓ Yordam — o'quvchi\n\n" +
                $"• {SubmitAnswersButton} — o'qituvchi bergan test kodini, keyin javoblaringizni yuborasiz. " +
                "Javoblar tasdiqlashingizdan oldin ko'rsatiladi.\n" +
                $"• {MyResultsButton} — natijalaringiz; xato savollar test yopilgach ko'rinadi.\n" +
                $"• {MyAttendanceButton} va {MyPaymentsButton} — shu oydagi davomat va to'lovlar.\n" +
                $"• {WriteAppealButton} — o'qituvchi yoki administratsiyaga savol.\n" +
                $"• {MoreButton} — guruhga qo'shilish, ota-ona kodi va boshqalar.\n\n" +
                $"Biror narsa noto'g'ri ketsa, «{CancelButton}» yoki /start bosing.",

            TelegramUserRole.Parent =>
                "❓ Yordam — ota-ona\n\n" +
                $"• {AddChildButton} — farzandingiz yuborgan havolani oching yoki uning kodini kiriting. " +
                $"Farzandingiz uni botdagi «{ParentCodeButton}» bo'limidan oladi.\n" +
                $"• {MyChildrenButton} — natijalar, davomat va to'lovlar.\n" +
                "• Test natijalari, darsga kelmagani va to'lovlar haqida xabarlar o'zi keladi; " +
                "har yakshanba haftalik hisobot yuboriladi.\n" +
                $"• {WriteAppealButton} — o'qituvchi yoki administratsiyaga savol.\n\n" +
                $"Biror narsa noto'g'ri ketsa, «{CancelButton}» yoki /start bosing.",

            TelegramUserRole.Teacher =>
                "❓ Yordam — o'qituvchi\n\n" +
                $"• {MoreButton} → {CreateGroupButton} — guruh ochasiz va o'quvchilarga havolasini yuborasiz.\n" +
                $"• {CreateExamButton} — test nomi, javoblar kaliti va guruhni tanlaysiz. " +
                "O'quvchilarga xabar o'zi boradi.\n" +
                $"• {MyExamsButton} — reyting, topshirmaganlar va ularga eslatma, savollar tahlili, " +
                "izoh yozish, muddat belgilash va testni yopish. Yopilgach o'quvchilar xatolarini ko'radi.\n" +
                $"• {AttendanceButton} — bugungi yoki kechagi darsga kelmaganlarni belgilaysiz.\n" +
                $"• {MyGroupsButton} — guruh nomini o'zgartirish, o'quvchini chiqarish.\n" +
                $"• {MoreButton} → {AnnouncementButton} — guruh o'quvchilari va ota-onalariga xabar.\n" +
                $"• {AppealsInboxButton} — sizga yozilgan savollar.\n\n" +
                $"Biror narsa noto'g'ri ketsa, «{CancelButton}» yoki /start bosing.",

            _ =>
                "❓ Yordam — administrator\n\n" +
                "Sizda o'qituvchining barcha imkoniyatlari bor, barcha guruhlar uchun. Qo'shimcha:\n" +
                $"• {PaymentsButton} — to'lov kiritish, qarzdorlar, oylik hisobot.\n" +
                $"• {WebPanelButton} — brauzerda to'liq jadvallar, lidlar va hisobotlar.\n" +
                $"• {MoreButton} → {AssignTeacherButton} — ro'yxatdan o'tgan odamni o'qituvchi qilish.\n" +
                $"• {MoreButton} → {StatisticsButton} — umumiy sonlar.\n\n" +
                $"Biror narsa noto'g'ri ketsa, «{CancelButton}» yoki /start bosing."
        };
        public const string Cancelled = "Bekor qilindi.";
        public const string UnknownCommand = "Tushunmadim. Iltimos, menyudagi tugmalardan foydalaning 👇";
        public const string UnexpectedError = "Kutilmagan xatolik yuz berdi. Birozdan so'ng qayta urinib ko'ring.";
        public const string NotFound = "Ma'lumot topilmadi.";
        public const string UseButtonsAbove = "Iltimos, yuqoridagi tugmalardan birini tanlang yoki bekor qiling.";
        public const string Contact = CenterName + "\n\nSavol va takliflar uchun: @Hamroliyev_19";

        public static string ContactWith(string contactInfo) => $"{CenterName}\n\n{contactInfo}";

        public static string PaymentDetails(string paymentDetails) =>
            $"\n\n💳 To'lov uchun:\n{paymentDetails}";

        public static string DailySummary(
            DateTime day,
            int newUserCount,
            int newLeadCount,
            int waitingLeadCount,
            int openAppealCount,
            int submissionCount,
            int absentCount,
            int paymentCount,
            decimal paymentTotal)
        {
            return $"🌙 Kunlik xulosa — {ShortDate(day)}\n\n" +
                $"Yangi ro'yxatdan o'tganlar: {newUserCount}\n" +
                $"Yangi lidlar: {newLeadCount} (bog'lanish kutayotgani: {waitingLeadCount})\n" +
                $"Javob kutayotgan murojaatlar: {openAppealCount}\n" +
                $"Topshirilgan testlar: {submissionCount}\n" +
                $"Darsga kelmaganlar: {absentCount}\n" +
                $"Kiritilgan to'lovlar: {Money(paymentTotal)} ({paymentCount} ta)";
        }

        // Groups
        public const string AskGroupName = "Yangi guruh nomini yuboring.\n\nMasalan: 9-A matematika";
        public const string GroupNameTooLong = "Guruh nomi 100 belgidan oshmasligi kerak. Qayta yuboring.";
        public const string NoGroups = "Sizda hali guruh yo'q. «" + CreateGroupButton + "» tugmasi orqali yarating.";
        public const string ChooseGroup = "Guruhni tanlang:";
        public const string AskJoinCode = "Guruhga qo'shilish kodini yuboring (uni o'qituvchingiz beradi).";
        public const string GroupNotFound = "Bunday kodli guruh topilmadi. Kodni tekshirib, qayta yuboring.";

        public static string GroupCreated(string name, string joinCode, string joinLink) =>
            $"Guruh yaratildi ✅\n\n👥 {name}\n\n" +
            $"O'quvchilarga shu havolani yuboring — bosgan o'quvchi guruhga qo'shiladi:\n{joinLink}\n\n" +
            $"Havola ochilmasa: «{MoreButton}» → «{JoinGroupButton}» va kod {joinCode}";

        public static string GroupCard(
            string name,
            string joinCode,
            string joinLink,
            decimal monthlyFee,
            IReadOnlyList<string> studentNames)
        {
            string fee = monthlyFee > 0 ? Money(monthlyFee) : "belgilanmagan";

            string members = studentNames.Count == 0
                ? "Hali o'quvchi qo'shilmagan."
                : NumberedList(studentNames);

            return $"👥 {name}\nQo'shilish havolasi: {joinLink}\nKod: {joinCode}\n" +
                $"Oylik to'lov: {fee}\n" +
                $"O'quvchilar soni: {studentNames.Count}\n\n{members}";
        }

        public static string JoinedGroup(string name) => $"Siz «{name}» guruhiga qo'shildingiz ✅";
        public static string AlreadyInGroup(string name) => $"Siz allaqachon «{name}» guruhidasiz.";

        public static string StudentJoinedGroup(string studentName, string groupName) =>
            $"👤 {studentName} «{groupName}» guruhiga qo'shildi.";

        // Exam creation
        public const string AskExamName = "Test nomini yuboring.\n\nMasalan: Algebra, 3-nazorat ishi";
        public const string ExamNameTooLong = "Test nomi 200 belgidan oshmasligi kerak. Qayta yuboring.";

        public const string AskAnswerKey =
            "To'g'ri javoblar kalitini yuboring.\n\n" +
            "Ikki xil ko'rinishda yozish mumkin:\n" +
            "• abcdabcd...\n" +
            "• 1a2b3c4d...\n\n" +
            "Savollar soni kalitdagi javoblar soniga teng bo'ladi (ko'pi bilan 100 ta).";

        public const string AskExamGroup = "Test qaysi guruhga beriladi?";
        public const string NoExams = "Sizda hali test yo'q. «" + CreateExamButton + "» tugmasi orqali yarating.";
        public const string ChooseExam = "Testni tanlang:";
        public const string ExamClosed = "Test yopildi 🔒 Endi javoblar qabul qilinmaydi.";
        public const string ExamAlreadyClosed = "Bu test allaqachon yopilgan.";
        public const string NoResultsYet = "Bu testni hali hech kim topshirmagan.";

        public static string ExamCreated(string card) =>
            $"Test yaratildi ✅\n\n{card}\n\n" +
            "Guruh o'quvchilariga xabar yuborildi. Boshqalarga havolani yuboring yoki test kodini ayting.";

        public static string ExamCard(
            string name,
            string testKey,
            string examLink,
            DateTime? deadlineUtc,
            int questionCount,
            bool isOpen,
            string groupName,
            int submittedCount,
            int assignedCount,
            decimal? averageScore)
        {
            string status = isOpen ? "Ochiq ✅" : "Yopilgan 🔒";
            string average = averageScore is null ? "—" : $"{Percent(averageScore.Value)}%";

            return $"📝 {name}\n" +
                $"Test kodi: {testKey}\n" +
                (examLink is null ? string.Empty : $"Havola: {examLink}\n") +
                $"Savollar soni: {questionCount}\n" +
                $"Holati: {status}\n" +
                (deadlineUtc is null ? string.Empty : $"⏰ Muddat: {Moment(deadlineUtc.Value)}\n") +
                $"Guruh: {groupName ?? "guruhsiz"}\n" +
                $"Topshirganlar: {submittedCount} / {assignedCount}\n" +
                $"O'rtacha natija: {average}";
        }

        public static string ChooseExamDeadline(string examName) =>
            $"«{examName}» testi qachongacha javob qabul qilsin?\n\n" +
            "Muddat tugashi bilan test o'zi yopiladi va ota-onalarga yakuniy natija yuboriladi.";

        public static string ExamDeadlineSet(string examName, DateTime? deadlineUtc) =>
            deadlineUtc is null
                ? $"«{examName}» testi endi muddatsiz."
                : $"«{examName}» testining muddati: {Moment(deadlineUtc.Value)} ⏰\n\n" +
                  "Hali topshirmagan o'quvchilarga xabar yuborildi.";

        public static string ExamDeadlineNotice(string examName, DateTime deadlineUtc) =>
            $"⏰ «{examName}» testini {Moment(deadlineUtc)} gacha topshirish kerak.\n\n" +
            "Tayyor bo'lgach, pastdagi tugmani bosing 👇";

        public static string ExamClosedByDeadline(string examName, int submittedCount) =>
            $"⏰ «{examName}» testining muddati tugadi va test yopildi 🔒\n\n" +
            $"Topshirganlar: {submittedCount}. Natijalar «{MyExamsButton}» bo'limida.";

        // Teacher's comment on a result
        public const string ResultCommentTooLong = "Izoh 1000 belgidan oshmasligi kerak. Qisqartirib, qayta yuboring.";

        public static string ChooseResultToComment(string examName) =>
            $"«{examName}» — kimning natijasiga izoh yozasiz?\n\n💬 — izoh yozilgan.";

        public static string ResultToCommentLabel(
            string studentName,
            int correctCount,
            int totalQuestions,
            bool hasComment)
        {
            return $"{(hasComment ? "💬 " : string.Empty)}{studentName} — {correctCount}/{totalQuestions}";
        }

        public static string AskResultComment(string studentName, string examName) =>
            $"{studentName}ning «{examName}» natijasiga izohingizni bitta xabarda yozing.\n\n" +
            "U o'quvchining o'ziga va ota-onasiga yuboriladi.";

        public static string ResultCommentSaved(string studentName) =>
            $"Izoh saqlandi va {studentName} hamda ota-onasiga yuborildi ✅";

        public static string ResultCommentNotification(string examName, string comment, string teacherName) =>
            $"💬 O'qituvchingiz «{examName}» natijangizga izoh yozdi\n\n{comment}\n\n— {teacherName}";

        public static string ChildResultCommentNotification(
            string childName,
            string examName,
            string comment,
            string teacherName)
        {
            return $"💬 O'qituvchi farzandingiz {childName}ning «{examName}» natijasiga izoh yozdi\n\n" +
                $"{comment}\n\n— {teacherName}";
        }

        public const string NobodyIsPending = "Test berilgan o'quvchilarning hammasi topshirgan ✅";

        public static string ExamNonSubmitters(string examName, IReadOnlyList<string> studentNames) =>
            $"⏳ «{examName}» testini hali topshirmaganlar ({studentNames.Count})\n\n{NumberedList(studentNames)}";

        public static string ExamReminder(string examName, int questionCount) =>
            $"🔔 Eslatma\n\n«{examName}» testini hali topshirmadingiz ({questionCount} ta savol).\n\n" +
            "Tayyor bo'lgach, pastdagi tugmani bosing va javoblaringizni yuboring 👇";

        public static string ExamRemindersSent(int studentCount) =>
            $"Eslatma {studentCount} ta o'quvchiga yuborildi ✅";

        public static string QuestionAnalysisTitle(string examName, int answerCount) =>
            $"📈 «{examName}» — savollar tahlili\n" +
            $"Topshirganlar: {answerCount}. Eng qiyin savollar tepada.\n";

        public static string QuestionAnalysisLine(
            int number,
            int correctCount,
            int answerCount,
            char correctAnswer,
            char? mostCommonWrongAnswer)
        {
            decimal correctRate = Math.Round((decimal)correctCount / answerCount * 100, 0);
            string line = $"{number}-savol: {Percent(correctRate)}% to'g'ri ({correctCount}/{answerCount}) · javob {correctAnswer}";

            return mostCommonWrongAnswer is null
                ? line
                : line + $" · ko'p xato: {mostCommonWrongAnswer}";
        }

        public static string ExamResults(string examName, IReadOnlyList<string> lines) =>
            $"📊 «{examName}» natijalari\n\n{NumberedList(lines)}";

        public static string ResultLine(string studentName, int correctCount, int totalQuestions, decimal score) =>
            $"{studentName} — {correctCount}/{totalQuestions} ({Percent(score)}%)";

        public static string NewExamNotification(
            string name,
            string groupName,
            int questionCount)
        {
            return "🆕 Yangi test!\n\n" +
                $"{name}\n" +
                $"Guruh: {groupName}\n" +
                $"Savollar soni: {questionCount}\n\n" +
                "Tayyor bo'lgach, pastdagi tugmani bosing va javoblaringizni yuboring 👇";
        }

        // Submitting answers
        public const string AskExamCode = "Test kodini yuboring (uni o'qituvchingiz beradi).";
        public const string ExamNotFound = "Bunday kodli ochiq test topilmadi. Kodni tekshirib, qayta yuboring.";
        public const string AnswersPreviewExpired =
            "Bu tasdiqlash eskirgan. Javob yuborish uchun «" + SubmitAnswersButton + "» tugmasini bosing.";

        // The answers laid out by question, five to a row, so a typing slip is easy to see
        public static string AnswersPreview(string examName, string answers)
        {
            var rows = new List<string>();
            var unanswered = new List<int>();

            for (int start = 0; start < answers.Length; start += 5)
            {
                var cells = new List<string>();

                for (int index = start; index < Math.Min(start + 5, answers.Length); index++)
                {
                    bool isAnswered = answers[index] != AnswerSheet.Unanswered;
                    cells.Add($"{index + 1}-{(isAnswered ? answers[index].ToString() : "✗")}");

                    if (!isAnswered)
                    {
                        unanswered.Add(index + 1);
                    }
                }

                rows.Add(string.Join("   ", cells));
            }

            string warning = unanswered.Count == 0
                ? string.Empty
                : $"\n\n⚠️ Javobsiz qolgan savollar: {string.Join(", ", unanswered)}";

            return $"📝 {examName}\n\nJavoblaringiz:\n{string.Join("\n", rows)}{warning}\n\n" +
                "Hammasi to'g'rimi? Tasdiqlaganingizdan keyin o'zgartirib bo'lmaydi.\n" +
                "Tuzatish uchun javoblarni qaytadan yozib yuborsangiz ham bo'ladi.";
        }

        public const string ExamNoLongerOpen = "Bu test yopilgan yoki siz uni topshirib bo'lgansiz.";
        public const string NoMyResults = "Siz hali birorta test topshirmagansiz.";

        public static string AskAnswers(string examName, int questionCount) =>
            $"📝 {examName}\nSavollar soni: {questionCount}\n\n" +
            "Javoblaringizni bitta xabarda yuboring:\n" +
            "• abcdabcd...\n" +
            "• 1a2b3c4d... (bu ko'rinishda bilmagan savolni tashlab ketish mumkin)";

        public static string AlreadySubmitted(string examName, int correctCount, int totalQuestions, decimal score) =>
            $"Siz «{examName}» testini topshirib bo'lgansiz.\n\n" +
            $"To'g'ri javoblar: {correctCount} / {totalQuestions}\nNatija: {Percent(score)}%";

        public static string SubmissionAccepted(string examName, int correctCount, int totalQuestions, decimal score) =>
            "✅ Javoblaringiz qabul qilindi\n\n" +
            $"{examName}\n" +
            $"To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
            $"Natija: {Percent(score)}%\n\n" +
            $"Xato qilgan savollaringizni test yopilgach «{MyResultsButton}» bo'limida ko'rasiz.";

        public static string SubmissionReceived(
            string studentName,
            string examName,
            int correctCount,
            int totalQuestions,
            decimal score)
        {
            return $"📥 {studentName} «{examName}» testini topshirdi: " +
                $"{correctCount}/{totalQuestions} ({Percent(score)}%)";
        }

        public static string MyResults(IReadOnlyList<string> lines) =>
            $"📊 So'nggi natijalaringiz\n\n{string.Join("\n\n", lines)}";

        // wrongQuestionNumbers is null while the exam is still open
        public static string MyResultLine(
            string examName,
            int correctCount,
            int totalQuestions,
            decimal score,
            IReadOnlyList<int> wrongQuestionNumbers,
            string teacherComment = null)
        {
            string line = $"📝 {examName} — {correctCount}/{totalQuestions} ({Percent(score)}%)";

            if (wrongQuestionNumbers is null)
            {
                line += "\n   ⏳ Xatolar test yopilgach ko'rinadi";
            }
            else if (wrongQuestionNumbers.Count == 0)
            {
                line += "\n   🎉 Xatosiz!";
            }
            else
            {
                line += $"\n   ❌ Xato savollar: {string.Join(", ", wrongQuestionNumbers)}";
            }

            return string.IsNullOrWhiteSpace(teacherComment)
                ? line
                : line + $"\n   💬 O'qituvchi: {teacherComment}";
        }

        public static string AnswerSheetErrorText(AnswerSheetError error, int? questionCount = null) =>
            error switch
            {
                AnswerSheetError.Empty => "Javoblar bo'sh. Qayta yuboring.",

                AnswerSheetError.DuplicateQuestion =>
                    "Bitta savol raqami ikki marta yozilgan. Tekshirib, qayta yuboring.",

                AnswerSheetError.TooManyQuestions =>
                    $"Savollar soni {AnswerSheet.MaxQuestions} tadan oshmasligi kerak.",

                AnswerSheetError.IncompleteKey =>
                    "Kalitda ayrim savollarning javobi yo'q. Har bir savol uchun javob yozing.",

                AnswerSheetError.CountMismatch =>
                    $"Bu testda {questionCount} ta savol bor, javoblaringiz soni mos kelmadi. " +
                    "Tekshirib, qayta yuboring.",

                _ => "Javoblar formati noto'g'ri. Namuna: abcdabcd yoki 1a2b3c4d. Qayta yuboring."
            };

        // Parents
        public const string AskChildCode =
            "Farzandingizning kodini yuboring.\n\n" +
            "Kodni farzandingiz botdagi «" + ParentCodeButton + "» tugmasi orqali oladi.";

        public const string ChildNotFound = "Bunday kodli o'quvchi topilmadi. Kodni tekshirib, qayta yuboring.";
        public const string NoChildren = "Sizga hali farzand ulanmagan. «" + AddChildButton + "» tugmasini bosing.";
        public const string ChooseChild = "Farzandingizni tanlang:";

        public static string ParentLinkCode(string code, string parentLink) =>
            "👨‍👩‍👧 Ota-onangizni ulash\n\n" +
            $"Shu havolani ota-onangizga yuboring — ular ochsa, sizga ulanadi:\n{parentLink}\n\n" +
            $"Havola ochilmasa: «{AddChildButton}» va kod {code}\n\n" +
            "Shundan so'ng test natijalaringiz, davomatingiz va to'lovlaringiz ularga ham ko'rinadi.";

        public static string ChildLinked(string childName) =>
            $"{childName} farzandingiz sifatida ulandi ✅\n\n" +
            "Endi uning test natijalari sizga avtomatik yuboriladi.";

        public static string ChildAlreadyLinked(string childName) => $"{childName} allaqachon sizga ulangan.";

        public static string ParentLinkedNotification(string parentName) =>
            $"👨‍👩‍👧 {parentName} sizni farzandi sifatida qo'shdi. " +
            "Endi test natijalaringiz unga ham yuboriladi.";

        // Everything about one child in a single message
        public static string ChildCard(string results, string attendance, string payments) =>
            $"{results}\n\n{attendance}\n\n{payments}";

        public static string ChildNoResults(string childName) => $"{childName} hali birorta test topshirmagan.";

        public static string ChildResults(string childName, IReadOnlyList<string> lines) =>
            $"📊 {childName} — so'nggi natijalar\n\n{string.Join("\n\n", lines)}";

        public static string ChildSubmitted(
            string childName,
            string examName,
            int correctCount,
            int totalQuestions,
            decimal score)
        {
            return $"📥 Farzandingiz {childName} «{examName}» testini topshirdi.\n\n" +
                $"To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
                $"Natija: {Percent(score)}%";
        }

        public static string ChildExamReport(
            string childName,
            string examName,
            int correctCount,
            int totalQuestions,
            decimal score,
            int rank,
            int participantCount,
            IReadOnlyList<int> wrongQuestionNumbers)
        {
            string mistakes = wrongQuestionNumbers.Count == 0
                ? "🎉 Xatosiz!"
                : $"❌ Xato savollar: {string.Join(", ", wrongQuestionNumbers)}";

            return $"📊 «{examName}» testi yakunlandi\n\n" +
                $"{childName}\n" +
                $"To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
                $"Natija: {Percent(score)}%\n" +
                $"O'rni: {rank} / {participantCount}\n" +
                mistakes;
        }

        public static string ChildMissedExam(string childName, string examName) =>
            $"⚠️ Farzandingiz {childName} «{examName}» testini topshirmadi. Test yopildi.";

        public static string WeeklyReport(IReadOnlyList<string> childSections) =>
            $"🗓 Haftalik hisobot\n\n{string.Join("\n\n", childSections)}";

        public static string WeeklyChildSection(
            string childName,
            IReadOnlyList<string> resultLines,
            decimal? averageScore,
            int missedCount,
            int lessonCount,
            int attendedCount)
        {
            var lines = new List<string> { $"👤 {childName}" };
            lines.AddRange(resultLines);

            if (averageScore is not null)
            {
                lines.Add($"📊 O'rtacha natija: {Percent(averageScore.Value)}%");
            }

            if (missedCount > 0)
            {
                lines.Add($"⚠️ Topshirilmagan testlar: {missedCount}");
            }

            if (lessonCount > 0)
            {
                lines.Add($"📅 Davomat: {attendedCount}/{lessonCount} dars");
            }

            return string.Join("\n", lines);
        }

        public static string WeeklyResultLine(string examName, int correctCount, int totalQuestions, decimal score) =>
            $"• {examName} — {correctCount}/{totalQuestions} ({Percent(score)}%)";

        // Group management
        public const string RemovalListExpired =
            "Bu ro'yxat eskirgan. Guruh kartasidagi «" + RemoveStudentButton + "» tugmasini qayta bosing.";

        public static string AskNewGroupName(string currentName) =>
            $"«{currentName}» guruhining yangi nomini yuboring.";

        public static string GroupRenamed(string oldName, string newName) =>
            $"Guruh nomi o'zgartirildi ✅\n\n«{oldName}» → «{newName}»";

        public static string ChooseStudentToRemove(string groupName) =>
            $"«{groupName}» guruhidan qaysi o'quvchini chiqarasiz?\n\n" +
            "Uning natijalari, davomati va to'lovlari saqlanib qoladi.";

        public static string StudentRemovedFromGroup(string studentName, string groupName) =>
            $"{studentName} «{groupName}» guruhidan chiqarildi ✅";

        public static string GroupAssignedToYou(string groupName) =>
            $"Sizga «{groupName}» guruhi biriktirildi. U endi «{MyGroupsButton}» bo'limida ko'rinadi.";

        public static string YouWereRemovedFromGroup(string groupName) =>
            $"Siz «{groupName}» guruhidan chiqarildingiz. Savol bo'lsa, «{WriteAppealButton}» orqali yozing.";

        // Announcements
        public const string AllGroups = "barcha guruhlar";
        public const string ChooseAnnouncementGroup = "E'lon qaysi guruhga yuboriladi?";
        public const string AnnouncementTooLong = "E'lon 1000 belgidan oshmasligi kerak. Qisqartirib, qayta yuboring.";

        public static string AskAnnouncementText(string audience) =>
            $"Kimga: {audience} — o'quvchilar va ularning ota-onalari.\n\n" +
            "E'lon matnini bitta xabarda yozib yuboring.";

        public static string Announcement(string audience, string text, string authorName) =>
            $"📢 E'lon — {audience}\n\n{text}\n\n— {authorName}";

        public static string AnnouncementSent(int recipientCount) =>
            $"E'lon {recipientCount} kishiga yuborildi ✅";

        // Attendance
        public const string ChooseYesterdayAttendanceGroup = "Qaysi guruhning kechagi davomatini belgilaysiz?";
        public const string ChooseAttendanceGroup = "Qaysi guruhning bugungi davomatini belgilaysiz?";
        public const string GroupHasNoStudents = "Bu guruhda hali o'quvchi yo'q.";
        public const string TooManyAbsent = "Bir varaqada 50 tadan ortiq o'quvchini «kelmadi» deb belgilab bo'lmaydi.";

        public const string AttendanceSheetExpired =
            "Bu davomat varaqasi eskirgan. «" + AttendanceButton + "» tugmasini qayta bosing.";

        public static string AttendanceSheet(
            string groupName,
            DateTime lessonDate,
            int presentCount,
            int absentCount)
        {
            return $"📅 Davomat — {groupName}, {ShortDate(lessonDate)}\n\n" +
                $"Kelmagan o'quvchining ismini bosing, so'ng «{SaveAttendanceButton}»ni bosing.\n\n" +
                $"✅ Kelgan: {presentCount} · ❌ Kelmagan: {absentCount}";
        }

        public static string AttendanceStudentLabel(string studentName, bool isPresent) =>
            $"{(isPresent ? "✅" : "❌")} {studentName}";

        public static string AttendanceSaved(
            string groupName,
            DateTime lessonDate,
            int presentCount,
            IReadOnlyList<string> absentNames)
        {
            string absent = absentNames.Count == 0
                ? "Hamma kelgan 🎉"
                : $"❌ Kelmaganlar ({absentNames.Count}):\n{NumberedList(absentNames)}";

            return $"📅 Davomat saqlandi ✅\n\n{groupName}, {ShortDate(lessonDate)}\n" +
                $"✅ Kelgan: {presentCount}\n{absent}";
        }

        public static string ChildAbsentNotification(string childName, string groupName, DateTime lessonDate)
        {
            string day = lessonDate == BotClock.TashkentToday()
                ? $"bugun ({ShortDate(lessonDate)})"
                : $"{ShortDate(lessonDate)} kuni";

            return $"⚠️ Farzandingiz {childName} {day} «{groupName}» darsiga kelmadi.";
        }

        public static string NoAttendanceThisMonth(DateTime month) =>
            $"📅 Davomat — {MonthName(month)}\nBu oyda hali davomat belgilanmagan.";

        public static string AttendanceSummary(
            DateTime month,
            int lessonCount,
            int presentCount,
            IReadOnlyList<DateTime> absentDates)
        {
            string summary = $"📅 Davomat — {MonthName(month)}\n" +
                $"Darslar: {lessonCount} · Qatnashgan: {presentCount} " +
                $"({Percent(Math.Round((decimal)presentCount / lessonCount * 100, 0))}%)";

            return absentDates.Count == 0
                ? summary
                : summary + $"\n❌ Kelmagan kunlar: {string.Join(", ", absentDates.Select(ShortDate))}";
        }

        // Payments
        public const string ChoosePaymentGroup = "Qaysi guruh o'quvchisi uchun to'lov kiritasiz?";
        public const string NoGroupsAtAll = "Hali birorta guruh yaratilmagan.";
        public const string InvalidAmount = "Summa noto'g'ri. Faqat raqam yuboring, masalan: 400000";
        public const string NoPaymentInfo = "💰 To'lovlar\nHozircha to'lov ma'lumoti yo'q.";

        public const string PaymentSessionExpired =
            "To'lov kiritish jarayoni eskirgan. «" + PaymentsButton + "» tugmasini qayta bosing.";

        public const string NoFeeGroups =
            "Oylik to'lovi belgilangan guruh yo'q. Guruh kartasidagi «" + SetGroupFeeButton +
            "» tugmasi orqali belgilang.";

        public static string PaymentsMenu(DateTime month) =>
            $"💰 To'lovlar — {MonthName(month)}\n\nTo'lovlar bu yerda faqat qayd qilinadi.";

        public static string PaymentGroupLabel(string groupName, decimal monthlyFee) =>
            monthlyFee > 0 ? $"{groupName} · {Money(monthlyFee)}" : groupName;

        public static string ChoosePaymentStudent(string groupName, DateTime month) =>
            $"{groupName} — o'quvchini tanlang.\n\n❗ — {MonthName(month)} uchun qarzi bor.";

        public static string PaymentStudentLabel(string studentName, bool hasDebt) =>
            $"{(hasDebt ? "❗" : "✅")} {studentName}";

        public static string PaymentStudentCard(
            string studentName,
            string groupName,
            decimal monthlyFee,
            DateTime month,
            decimal paidAmount,
            decimal debt)
        {
            string fee = monthlyFee > 0 ? Money(monthlyFee) : "belgilanmagan";

            return $"👤 {studentName}\nGuruh: {groupName}\nOylik to'lov: {fee}\n\n" +
                $"{MonthName(month)}:\nTo'langan: {Money(paidAmount)}\nQarz: {Money(debt)}\n\n" +
                "To'lov qaysi oy uchun?";
        }

        public static string PaymentPeriodButton(DateTime month) => $"{MonthName(month)} uchun";

        public static string AskPaymentAmount(DateTime month) =>
            $"{MonthName(month)} uchun to'lov summasini so'mda yuboring.\n\nMasalan: 400000";

        public static string PaymentRecorded(
            string studentName,
            string groupName,
            DateTime month,
            decimal amount,
            decimal remainingDebt)
        {
            return $"✅ To'lov qayd qilindi\n\nO'quvchi: {studentName}\nGuruh: {groupName}\n" +
                $"Oy: {MonthName(month)}\nSumma: {Money(amount)}\n{DebtLine(remainingDebt)}";
        }

        public static string PaymentReceivedNotification(
            string groupName,
            DateTime month,
            decimal amount,
            decimal remainingDebt)
        {
            return $"✅ To'lovingiz qabul qilindi\n\nGuruh: {groupName}\nOy: {MonthName(month)}\n" +
                $"Summa: {Money(amount)}\n{DebtLine(remainingDebt)}";
        }

        public static string ChildPaymentReceivedNotification(
            string childName,
            string groupName,
            DateTime month,
            decimal amount,
            decimal remainingDebt)
        {
            return $"✅ Farzandingiz {childName} uchun to'lov qabul qilindi\n\n" +
                $"Guruh: {groupName}\nOy: {MonthName(month)}\nSumma: {Money(amount)}\n{DebtLine(remainingDebt)}";
        }

        public static string NoDebtors(DateTime month) => $"{MonthName(month)} uchun qarzdor yo'q ✅";
        public static string DebtorsTitle(DateTime month) => $"📋 Qarzdorlar — {MonthName(month)}";

        public static string DebtorGroupSection(
            string groupName,
            decimal monthlyFee,
            IReadOnlyList<string> debtorLines)
        {
            return $"👥 {groupName} (oylik {Money(monthlyFee)})\n{NumberedList(debtorLines)}";
        }

        public static string DebtorLine(string studentName, decimal debt, string phoneNumber) =>
            $"{studentName} — {Money(debt)} · 📞 {phoneNumber ?? "—"}";

        public static string DebtReminder(string groupName, DateTime month, decimal debt) =>
            $"🔔 To'lov eslatmasi\n\n«{groupName}» guruhi, {MonthName(month)}.\n❗ Qarz: {Money(debt)}";

        public static string ChildDebtReminder(
            string childName,
            string groupName,
            DateTime month,
            decimal debt)
        {
            return $"🔔 To'lov eslatmasi\n\nFarzandingiz {childName}, «{groupName}» guruhi, " +
                $"{MonthName(month)}.\n❗ Qarz: {Money(debt)}";
        }

        public static string RemindersSent(int debtorCount) =>
            $"Eslatma {debtorCount} ta qarzdorga va ularning ota-onalariga yuborildi ✅";

        public static string MonthlyReportTitle(DateTime month) => $"📊 Oylik hisobot — {MonthName(month)}";

        public static string MonthlyReportGroupLine(
            string groupName,
            int studentCount,
            decimal expected,
            decimal collected,
            decimal debt)
        {
            return $"👥 {groupName} ({studentCount} o'quvchi)\n" +
                $"Kutilgan: {Money(expected)}\nTushgan: {Money(collected)}\nQarz: {Money(debt)}";
        }

        public static string MonthlyReportTotals(decimal expected, decimal collected, decimal debt) =>
            $"Σ Jami\nKutilgan: {Money(expected)}\nTushgan: {Money(collected)}\nQarz: {Money(debt)}";

        public static string AskGroupFee(string groupName) =>
            $"«{groupName}» guruhining bir o'quvchi uchun oylik to'lovini so'mda yuboring.\n\n" +
            "Masalan: 400000 (to'lovsiz guruh uchun 0)";

        public static string GroupFeeSet(string groupName, decimal monthlyFee) =>
            monthlyFee > 0
                ? $"«{groupName}» guruhining oylik to'lovi: {Money(monthlyFee)} ✅"
                : $"«{groupName}» guruhi to'lovsiz deb belgilandi ✅";

        public static string PaymentStatusLine(string groupName, decimal paidAmount, decimal monthlyFee)
        {
            decimal debt = Math.Max(0, monthlyFee - paidAmount);
            string status = debt > 0 ? $"❗ qarz {Money(debt)}" : "✅ to'langan";

            return $"👥 {groupName}: {Money(paidAmount)} / {Money(monthlyFee)} — {status}";
        }

        public static string PaymentHistoryLine(
            DateTime paidOn,
            decimal amount,
            string groupName,
            DateTime month)
        {
            return $"• {ShortDate(paidOn)} — {Money(amount)} ({groupName}, {MonthName(month)})";
        }

        public static string PaymentSummary(
            DateTime month,
            IReadOnlyList<string> statusLines,
            IReadOnlyList<string> historyLines)
        {
            var lines = new List<string> { $"💰 To'lovlar — {MonthName(month)}" };
            lines.AddRange(statusLines);

            if (historyLines.Count > 0)
            {
                lines.Add(string.Empty);
                lines.Add("So'nggi to'lovlar:");
                lines.AddRange(historyLines);
            }

            return string.Join("\n", lines);
        }

        // "400 000 so'm"
        public static string Money(decimal amount) =>
            amount.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', ' ') + " so'm";

        // "dekabr 2026"
        public static string MonthName(DateTime month) => $"{MonthNames[month.Month - 1]} {month.Year}";

        public static string ShortDate(DateTime date) =>
            date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

        private static string DebtLine(decimal remainingDebt) =>
            remainingDebt > 0 ? $"❗ Qolgan qarz: {Money(remainingDebt)}" : "✅ Bu oy uchun qarz yo'q";

        private static readonly string[] MonthNames =
        {
            "yanvar", "fevral", "mart", "aprel", "may", "iyun",
            "iyul", "avgust", "sentabr", "oktabr", "noyabr", "dekabr"
        };

        // Leads
        public const string AskLeadInterest =
            "Qaysi kurs yoki fanga yozilmoqchisiz? Bitta xabarda yozib yuboring.\n\n" +
            "Masalan: Matematika, 9-sinf, kechki guruh";

        public const string LeadInterestTooLong = "Matn 500 belgidan oshmasligi kerak. Qisqartirib, qayta yuboring.";

        public const string LeadCreated =
            "Arizangiz qabul qilindi ✅\n\nAdministratsiya tez orada siz bilan bog'lanadi.";

        public const string LeadAlreadyOpen =
            "Sizning arizangiz allaqachon qabul qilingan. Administratsiya siz bilan bog'lanadi.";

        public static string NewLeadNotification(
            string fullName,
            TelegramUserRole role,
            string phoneNumber,
            string interest)
        {
            return "🔔 Yangi ariza (lid)\n\n" +
                $"{fullName} ({RoleName(role)})\n" +
                $"Telefon: {phoneNumber}\n" +
                $"Qiziqishi: {interest}\n\n" +
                "Holatini veb-paneldagi «Lidlar» bo'limida yuriting.";
        }

        // Appeals
        public const string Administration = "Administratsiya";
        public const string ChooseAppealRecipient = "Murojaatingiz kimga yo'llanadi?";
        public const string AppealTextTooLong = "Matn 2000 belgidan oshmasligi kerak. Qisqartirib, qayta yuboring.";
        public const string NoMyAppeals = "Siz hali murojaat yozmagansiz.";
        public const string MyAppealsTitle = "📬 So'nggi murojaatlaringiz";
        public const string NoOpenAppeals = "Javob kutayotgan murojaat yo'q ✅";
        public const string ChooseAppeal = "Javob kutayotgan murojaatlar:";

        public static string AskAppealText(string recipientName) =>
            $"Kimga: {recipientName}\n\nMurojaatingizni bitta xabarda yozib yuboring.";

        public static string AppealCreated(int number, string recipientName) =>
            $"Murojaatingiz qabul qilindi ✅\n\n№{number} · Kimga: {recipientName}\n\n" +
            "Javob kelishi bilan shu yerda xabar olasiz.";

        public static string NewAppealNotification(string card) => $"🔔 Yangi murojaat\n\n{card}";

        public static string AppealListLabel(int number, string authorName) =>
            $"№{number} · {authorName ?? "—"}";

        public static string AppealCard(
            int number,
            string authorName,
            TelegramUserRole authorRole,
            string authorPhoneNumber,
            string recipientName,
            DateTime createdAtUtc,
            AppealStatus status,
            string text,
            string answerText)
        {
            string card = $"📨 Murojaat №{number}\n" +
                $"{authorName ?? "—"} ({RoleName(authorRole)})\n" +
                $"Telefon: {authorPhoneNumber ?? "—"}\n" +
                $"Kimga: {recipientName}\n" +
                $"Vaqti: {TashkentTime(createdAtUtc)}\n" +
                $"Holati: {AppealStatusName(status)}\n\n" +
                text;

            return string.IsNullOrWhiteSpace(answerText)
                ? card
                : card + $"\n\n💬 Javob:\n{answerText}";
        }

        public static string AskAppealAnswer(int number) =>
            $"№{number} murojaatga javobingizni bitta xabarda yozib yuboring.";

        public static string AppealAnswered(int number) =>
            $"№{number} murojaatga javob yuborildi ✅";

        public static string AppealClosed(int number) => $"№{number} murojaat javobsiz yopildi 🔒";

        public static string AppealAlreadyHandled(int number) =>
            $"№{number} murojaat allaqachon ko'rib chiqilgan.";

        public static string AppealAnswerNotification(
            int number,
            string text,
            string answerText,
            string answeredByName)
        {
            return $"💬 №{number} murojaatingizga javob keldi\n\n" +
                $"❓ {Excerpt(text, 300)}\n\n" +
                $"💬 {answerText}\n\n" +
                $"— {answeredByName}";
        }

        public static string AppealClosedNotification(int number) =>
            $"🔒 №{number} murojaatingiz ko'rib chiqildi va yopildi.";

        public static string MyAppealLine(
            int number,
            string recipientName,
            AppealStatus status,
            string text,
            string answerText)
        {
            string line = $"№{number} · Kimga: {recipientName} · {AppealStatusName(status)}\n" +
                $"❓ {Excerpt(text, 200)}";

            return string.IsNullOrWhiteSpace(answerText)
                ? line
                : line + $"\n💬 {Excerpt(answerText, 500)}";
        }

        public static string AppealStatusName(AppealStatus status) => status switch
        {
            AppealStatus.Answered => "✅ Javob berilgan",
            AppealStatus.Closed => "🔒 Yopilgan",
            _ => "⏳ Javob kutilmoqda"
        };

        public static string RoleName(TelegramUserRole role) => role switch
        {
            TelegramUserRole.Admin => "admin",
            TelegramUserRole.Teacher => "o'qituvchi",
            TelegramUserRole.Parent => "ota-ona",
            _ => "o'quvchi"
        };

        // Joins the lines under a title, starting a new message whenever
        // Telegram's message size limit would be exceeded.
        public static List<string> SplitIntoMessages(
            string title,
            IReadOnlyList<string> lines,
            string separator = "\n\n")
        {
            const int maxLength = 3800;
            var messages = new List<string>();
            string current = title;

            foreach (string line in lines)
            {
                if (current.Length + line.Length + separator.Length > maxLength)
                {
                    messages.Add(current);
                    current = line;
                }
                else
                {
                    current += separator + line;
                }
            }

            messages.Add(current);

            return messages;
        }

        // Admin
        public const string AskTeacherPhone =
            "O'qituvchi qilib tayinlanadigan foydalanuvchining telefon raqamini yuboring.\n\n" +
            "Masalan: +998901234567\n\nU avval botda ro'yxatdan o'tgan bo'lishi kerak.";

        public const string UserByPhoneNotFound =
            "Bu raqam bilan ro'yxatdan o'tgan foydalanuvchi topilmadi. " +
            "Avval u botga /start bosib, ro'yxatdan o'tsin. Raqamni qayta yuboring yoki bekor qiling.";

        public const string YouAreTeacherNow =
            "Sizga o'qituvchi huquqi berildi 👩‍🏫\n\nEndi guruh va test yaratishingiz mumkin 👇";

        public static string WebPanelLogin(string panelUrl, string code, int validMinutes) =>
            $"🖥 Veb-panel\n\n{panelUrl}\n\n🔑 Kirish kodi: {code}\n\n" +
            $"Kod {validMinutes} daqiqa amal qiladi va faqat bir marta ishlaydi. Uni hech kimga bermang.";

        public static string RoleChanged(TelegramUserRole role) =>
            $"Sizning rolingiz o'zgartirildi: {RoleName(role)}.\n\nMenyuni yangilash uchun /start bosing.";

        public static string TeacherAssigned(string fullName) => $"{fullName} o'qituvchi qilib tayinlandi ✅";
        public static string AlreadyStaff(string fullName) => $"{fullName} allaqachon o'qituvchi yoki admin.";

        public static string Statistics(
            int studentCount,
            int teacherCount,
            int parentCount,
            int groupCount,
            int examCount,
            int resultCount,
            int openAppealCount)
        {
            return "📈 Statistika\n\n" +
                $"O'quvchilar: {studentCount}\n" +
                $"O'qituvchilar: {teacherCount}\n" +
                $"Ota-onalar: {parentCount}\n" +
                $"Guruhlar: {groupCount}\n" +
                $"Testlar: {examCount}\n" +
                $"Topshirilgan javoblar: {resultCount}\n" +
                $"Javob kutayotgan murojaatlar: {openAppealCount}";
        }

        // Stored times are UTC; people read them in Tashkent time (UTC+5)
        // A stored UTC moment as people read it: Tashkent time
        public static string Moment(DateTime utc) => TashkentTime(utc);

        private static string TashkentTime(DateTime utc) =>
            utc.AddHours(5).ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);

        private static string Excerpt(string text, int maxLength) =>
            text.Length <= maxLength ? text : text.Substring(0, maxLength) + "…";

        private static string Percent(decimal value) =>
            value.ToString("0.##", CultureInfo.InvariantCulture);

        private static string NumberedList(IReadOnlyList<string> lines)
        {
            var numbered = new List<string>();

            for (int index = 0; index < lines.Count; index++)
            {
                numbered.Add($"{index + 1}. {lines[index]}");
            }

            return string.Join("\n", numbered);
        }
    }
}
