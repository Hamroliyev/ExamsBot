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
        public const string EnrollButton = "📝 Kursga yozilish";
        public const string ContactButton = "ℹ️ Aloqa";
        public const string CancelButton = "❌ Bekor qilish";
        public const string SharePhoneButton = "📱 Telefon raqamni yuborish";

        // Inline buttons
        public const string NoGroupButton = "Guruhsiz (faqat kod orqali)";
        public const string ExamResultsButton = "📊 Natijalar";
        public const string CloseExamButton = "🔒 Testni yopish";
        public const string SaveAttendanceButton = "💾 Saqlash";
        public const string AddPaymentButton = "➕ To'lov qo'shish";
        public const string DebtorsButton = "📋 Qarzdorlar";
        public const string MonthlyReportButton = "📊 Oylik hisobot";
        public const string SendRemindersButton = "🔔 Qarzdorlarga eslatma yuborish";
        public const string SetGroupFeeButton = "💵 Oylik to'lovni belgilash";
        public const string AdministrationButton = "🏢 Administratsiya";
        public const string AnswerAppealButton = "✍️ Javob berish";
        public const string CloseAppealButton = "🔒 Javobsiz yopish";

        // Registration
        public const string Welcome =
            CenterName + " botiga xush kelibsiz! 👋\n\n" +
            "Ro'yxatdan o'tish uchun pastdagi «" + SharePhoneButton + "» tugmasini bosing.";

        public const string AskFullName =
            "Rahmat! Endi ism va familiyangizni yuboring.\n\nMasalan: Ali Valiyev";

        public const string AskRole = "Kim sifatida ro'yxatdan o'tasiz? Pastdagi tugmalardan birini tanlang 👇";

        public static string ParentRegistrationCompleted(string firstName) =>
            $"Ro'yxatdan o'tdingiz, {firstName}! ✅\n\n" +
            $"Farzandingizni ulash uchun «{AddChildButton}» tugmasini bosing. " +
            $"Kodni farzandingiz botdagi «{ParentCodeButton}» tugmasi orqali oladi.";

        public static string RegistrationCompleted(string firstName) =>
            $"Ro'yxatdan o'tdingiz, {firstName}! ✅\n\nKerakli bo'limni menyudan tanlang 👇";

        // General
        public const string MenuTitle = CenterName + "\n\nKerakli bo'limni tanlang 👇";
        public const string Cancelled = "Bekor qilindi.";
        public const string UnknownCommand = "Tushunmadim. Iltimos, menyudagi tugmalardan foydalaning 👇";
        public const string UnexpectedError = "Kutilmagan xatolik yuz berdi. Birozdan so'ng qayta urinib ko'ring.";
        public const string NotFound = "Ma'lumot topilmadi.";
        public const string UseButtonsAbove = "Iltimos, yuqoridagi tugmalardan birini tanlang yoki bekor qiling.";
        public const string Contact = CenterName + "\n\nSavol va takliflar uchun: @Hamroliyev_19";

        // Groups
        public const string AskGroupName = "Yangi guruh nomini yuboring.\n\nMasalan: 9-A matematika";
        public const string GroupNameTooLong = "Guruh nomi 100 belgidan oshmasligi kerak. Qayta yuboring.";
        public const string NoGroups = "Sizda hali guruh yo'q. «" + CreateGroupButton + "» tugmasi orqali yarating.";
        public const string ChooseGroup = "Guruhni tanlang:";
        public const string AskJoinCode = "Guruhga qo'shilish kodini yuboring (uni o'qituvchingiz beradi).";
        public const string GroupNotFound = "Bunday kodli guruh topilmadi. Kodni tekshirib, qayta yuboring.";

        public static string GroupCreated(string name, string joinCode) =>
            $"Guruh yaratildi ✅\n\n👥 {name}\n🔑 Qo'shilish kodi: {joinCode}\n\n" +
            $"O'quvchilar botda «{JoinGroupButton}» tugmasini bosib, shu kodni yuborishadi.";

        public static string GroupCard(
            string name,
            string joinCode,
            decimal monthlyFee,
            IReadOnlyList<string> studentNames)
        {
            string fee = monthlyFee > 0 ? Money(monthlyFee) : "belgilanmagan";

            string members = studentNames.Count == 0
                ? "Hali o'quvchi qo'shilmagan."
                : NumberedList(studentNames);

            return $"👥 {name}\n🔑 Qo'shilish kodi: {joinCode}\n" +
                $"💵 Oylik to'lov: {fee}\n" +
                $"👤 O'quvchilar soni: {studentNames.Count}\n\n{members}";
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
            $"Test yaratildi ✅\n\n{card}\n\nO'quvchilar test kodi orqali javob yuborishadi.";

        public static string ExamCard(
            string name,
            string testKey,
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
                $"🔑 Test kodi: {testKey}\n" +
                $"❓ Savollar soni: {questionCount}\n" +
                $"📌 Holati: {status}\n" +
                $"👥 Guruh: {groupName ?? "guruhsiz"}\n" +
                $"📥 Topshirganlar: {submittedCount} / {assignedCount}\n" +
                $"📊 O'rtacha natija: {average}";
        }

        public static string ExamResults(string examName, IReadOnlyList<string> lines) =>
            $"📊 «{examName}» natijalari\n\n{NumberedList(lines)}";

        public static string ResultLine(string studentName, int correctCount, int totalQuestions, decimal score) =>
            $"{studentName} — {correctCount}/{totalQuestions} ({Percent(score)}%)";

        public static string NewExamNotification(
            string name,
            string groupName,
            int questionCount,
            string testKey)
        {
            return "🆕 Yangi test!\n\n" +
                $"📝 {name}\n" +
                $"👥 Guruh: {groupName}\n" +
                $"❓ Savollar soni: {questionCount}\n" +
                $"🔑 Test kodi: {testKey}\n\n" +
                $"Javob yuborish uchun «{SubmitAnswersButton}» tugmasini bosing va shu kodni kiriting.";
        }

        // Submitting answers
        public const string AskExamCode = "Test kodini yuboring (uni o'qituvchingiz beradi).";
        public const string ExamNotFound = "Bunday kodli ochiq test topilmadi. Kodni tekshirib, qayta yuboring.";
        public const string ExamNoLongerOpen = "Bu test yopilgan yoki siz uni topshirib bo'lgansiz.";
        public const string NoMyResults = "Siz hali birorta test topshirmagansiz.";

        public static string AskAnswers(string examName, int questionCount) =>
            $"📝 {examName}\n❓ Savollar soni: {questionCount}\n\n" +
            "Javoblaringizni bitta xabarda yuboring:\n" +
            "• abcdabcd...\n" +
            "• 1a2b3c4d... (bu ko'rinishda bilmagan savolni tashlab ketish mumkin)";

        public static string AlreadySubmitted(string examName, int correctCount, int totalQuestions, decimal score) =>
            $"Siz «{examName}» testini topshirib bo'lgansiz.\n\n" +
            $"✔️ To'g'ri javoblar: {correctCount} / {totalQuestions}\n📊 Natija: {Percent(score)}%";

        public static string SubmissionAccepted(string examName, int correctCount, int totalQuestions, decimal score) =>
            "Javoblaringiz qabul qilindi ✅\n\n" +
            $"📝 {examName}\n" +
            $"✔️ To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
            $"📊 Natija: {Percent(score)}%\n\n" +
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
            IReadOnlyList<int> wrongQuestionNumbers)
        {
            string line = $"📝 {examName} — {correctCount}/{totalQuestions} ({Percent(score)}%)";

            if (wrongQuestionNumbers is null)
            {
                return line + "\n   ⏳ Xatolar test yopilgach ko'rinadi";
            }

            return wrongQuestionNumbers.Count == 0
                ? line + "\n   🎉 Xatosiz!"
                : line + $"\n   ❌ Xato savollar: {string.Join(", ", wrongQuestionNumbers)}";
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

        public static string ParentLinkCode(string code) =>
            $"🔑 Ota-onangiz uchun kod: {code}\n\n" +
            $"Ota-onangiz botda «{RoleParentButton}» deb ro'yxatdan o'tadi va " +
            $"«{AddChildButton}» tugmasi orqali shu kodni yuboradi. " +
            "Shundan so'ng test natijalaringiz ularga ham yuboriladi.";

        public static string ChildLinked(string childName) =>
            $"{childName} farzandingiz sifatida ulandi ✅\n\n" +
            "Endi uning test natijalari sizga avtomatik yuboriladi.";

        public static string ChildAlreadyLinked(string childName) => $"{childName} allaqachon sizga ulangan.";

        public static string ParentLinkedNotification(string parentName) =>
            $"👨‍👩‍👧 {parentName} sizni farzandi sifatida qo'shdi. " +
            "Endi test natijalaringiz unga ham yuboriladi.";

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
                $"✔️ To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
                $"📊 Natija: {Percent(score)}%";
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
                $"👤 {childName}\n" +
                $"✔️ To'g'ri javoblar: {correctCount} / {totalQuestions}\n" +
                $"📊 Natija: {Percent(score)}%\n" +
                $"🏅 O'rni: {rank} / {participantCount}\n" +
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

        // Attendance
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

        public static string ChildAbsentNotification(string childName, string groupName, DateTime lessonDate) =>
            $"⚠️ Farzandingiz {childName} bugun ({ShortDate(lessonDate)}) «{groupName}» darsiga kelmadi.";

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

            return $"👤 {studentName}\n👥 {groupName}\n💵 Oylik to'lov: {fee}\n\n" +
                $"{MonthName(month)}:\n✅ To'langan: {Money(paidAmount)}\n❗ Qarz: {Money(debt)}\n\n" +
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
            return $"To'lov qayd qilindi ✅\n\n👤 {studentName}\n👥 {groupName}\n" +
                $"🗓 {MonthName(month)}\n💵 {Money(amount)}\n{DebtLine(remainingDebt)}";
        }

        public static string PaymentReceivedNotification(
            string groupName,
            DateTime month,
            decimal amount,
            decimal remainingDebt)
        {
            return $"💰 To'lovingiz qabul qilindi ✅\n\n👥 {groupName}\n🗓 {MonthName(month)}\n" +
                $"💵 {Money(amount)}\n{DebtLine(remainingDebt)}";
        }

        public static string ChildPaymentReceivedNotification(
            string childName,
            string groupName,
            DateTime month,
            decimal amount,
            decimal remainingDebt)
        {
            return $"💰 Farzandingiz {childName} uchun to'lov qabul qilindi ✅\n\n" +
                $"👥 {groupName}\n🗓 {MonthName(month)}\n💵 {Money(amount)}\n{DebtLine(remainingDebt)}";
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
                $"👤 {fullName} ({RoleName(role)})\n" +
                $"📞 {phoneNumber}\n" +
                $"📝 {interest}\n\n" +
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
                $"👤 {authorName ?? "—"} ({RoleName(authorRole)})\n" +
                $"📞 {authorPhoneNumber ?? "—"}\n" +
                $"➡️ Kimga: {recipientName}\n" +
                $"🕒 {TashkentTime(createdAtUtc)}\n" +
                $"📌 Holati: {AppealStatusName(status)}\n\n" +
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
        public static List<string> SplitIntoMessages(string title, IReadOnlyList<string> lines)
        {
            const int maxLength = 3800;
            var messages = new List<string>();
            string current = title;

            foreach (string line in lines)
            {
                if (current.Length + line.Length + 2 > maxLength)
                {
                    messages.Add(current);
                    current = line;
                }
                else
                {
                    current += "\n\n" + line;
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
                $"👤 O'quvchilar: {studentCount}\n" +
                $"👩‍🏫 O'qituvchilar: {teacherCount}\n" +
                $"👨‍👩‍👧 Ota-onalar: {parentCount}\n" +
                $"👥 Guruhlar: {groupCount}\n" +
                $"📝 Testlar: {examCount}\n" +
                $"📥 Topshirilgan javoblar: {resultCount}\n" +
                $"📨 Javob kutayotgan murojaatlar: {openAppealCount}";
        }

        // Stored times are UTC; people read them in Tashkent time (UTC+5)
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
