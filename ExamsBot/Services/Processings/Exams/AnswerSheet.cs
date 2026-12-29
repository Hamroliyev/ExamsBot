// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ExamsBot.Services.Processings.Exams
{
    public enum AnswerSheetError
    {
        None = 0,
        Empty,
        InvalidFormat,
        DuplicateQuestion,
        TooManyQuestions,
        IncompleteKey,
        CountMismatch
    }

    public class AnswerSheetScore
    {
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public int TotalQuestions { get; set; }
        public decimal ScorePercentage { get; set; }
        public List<int> WrongQuestionNumbers { get; set; } = new List<int>();
    }

    // How a class did on one question of an exam
    public class QuestionStat
    {
        public int Number { get; set; }
        public char CorrectAnswer { get; set; }
        public int CorrectCount { get; set; }

        // The wrong answer most students chose; null when nobody chose a wrong letter
        public char? MostCommonWrongAnswer { get; set; }
    }

    /// <summary>
    /// Parses and scores multiple-choice answers.
    /// Accepted input: "abcd...", "a b c d", "1a2b3c", "1-a 2-b", "1.a, 2.b".
    /// Normalized form: one lowercase letter per question, '-' for an unanswered one.
    /// </summary>
    public static class AnswerSheet
    {
        public const char Unanswered = '-';
        public const int MaxQuestions = 100;

        private static readonly Regex NumberedAnswer =
            new Regex(@"(\d+)\s*[-.):=]?\s*([a-z])", RegexOptions.Compiled);

        // Cyrillic letters that are commonly typed instead of the Latin look-alikes
        private static readonly Dictionary<char, char> CyrillicLookAlikes =
            new Dictionary<char, char>
            {
                ['а'] = 'a', ['в'] = 'b', ['б'] = 'b', ['с'] = 'c', ['д'] = 'd', ['е'] = 'e'
            };

        /// <summary>Parses the teacher's answer key: every question must have an answer.</summary>
        public static AnswerSheetError TryParseKey(string input, out string answerKey)
        {
            AnswerSheetError error = TryParse(input, out answerKey, out bool _);

            if (error == AnswerSheetError.None && answerKey.Contains(Unanswered))
            {
                answerKey = null;

                return AnswerSheetError.IncompleteKey;
            }

            return error;
        }

        /// <summary>
        /// Parses a student's submission for an exam with <paramref name="questionCount"/> questions.
        /// In numbered form questions may be skipped; in plain form every question is required.
        /// </summary>
        public static AnswerSheetError TryParseSubmission(
            string input,
            int questionCount,
            out string answers)
        {
            AnswerSheetError error = TryParse(input, out answers, out bool isNumbered);

            if (error != AnswerSheetError.None)
            {
                return error;
            }

            bool fits = isNumbered
                ? answers.Length <= questionCount
                : answers.Length == questionCount;

            if (!fits)
            {
                answers = null;

                return AnswerSheetError.CountMismatch;
            }

            answers = answers.PadRight(questionCount, Unanswered);

            return AnswerSheetError.None;
        }

        public static AnswerSheetScore Score(string answerKey, string studentAnswers)
        {
            studentAnswers = (studentAnswers ?? string.Empty)
                .PadRight(answerKey.Length, Unanswered);

            var score = new AnswerSheetScore { TotalQuestions = answerKey.Length };

            for (int index = 0; index < answerKey.Length; index++)
            {
                if (studentAnswers[index] == answerKey[index])
                {
                    score.CorrectCount++;
                }
                else
                {
                    score.WrongCount++;
                    score.WrongQuestionNumbers.Add(index + 1);
                }
            }

            score.ScorePercentage = score.TotalQuestions == 0
                ? 0
                : Math.Round((decimal)score.CorrectCount / score.TotalQuestions * 100, 2);

            return score;
        }

        // One entry per question, in question order
        public static List<QuestionStat> AnalyzeQuestions(
            string answerKey,
            IEnumerable<string> studentAnswerSheets)
        {
            List<string> sheets = studentAnswerSheets
                .Select(sheet => (sheet ?? string.Empty).PadRight(answerKey.Length, Unanswered))
                .ToList();

            var stats = new List<QuestionStat>();

            for (int index = 0; index < answerKey.Length; index++)
            {
                char correctAnswer = answerKey[index];
                List<char> given = sheets.Select(sheet => sheet[index]).ToList();

                // Ties go to the earlier letter, so the result does not depend on who submitted first
                char? mostCommonWrongAnswer = given
                    .Where(answer => answer != correctAnswer && answer != Unanswered)
                    .GroupBy(answer => answer)
                    .OrderByDescending(group => group.Count())
                    .ThenBy(group => group.Key)
                    .Select(group => (char?)group.Key)
                    .FirstOrDefault();

                stats.Add(new QuestionStat
                {
                    Number = index + 1,
                    CorrectAnswer = correctAnswer,
                    CorrectCount = given.Count(answer => answer == correctAnswer),
                    MostCommonWrongAnswer = mostCommonWrongAnswer
                });
            }

            return stats;
        }

        private static AnswerSheetError TryParse(string input, out string answers, out bool isNumbered)
        {
            answers = null;
            isNumbered = false;

            if (string.IsNullOrWhiteSpace(input))
            {
                return AnswerSheetError.Empty;
            }

            string text = new string(input.Trim().ToLowerInvariant()
                .Select(character => CyrillicLookAlikes.TryGetValue(character, out char latin)
                    ? latin
                    : character)
                .ToArray());

            isNumbered = text.Any(IsAsciiDigit);

            return isNumbered
                ? TryParseNumbered(text, out answers)
                : TryParsePlain(text, out answers);
        }

        private static AnswerSheetError TryParsePlain(string text, out string answers)
        {
            answers = null;
            string letters = new string(text.Where(character => !IsSeparator(character)).ToArray());

            if (letters.Length == 0 || !letters.All(IsAsciiLetter))
            {
                return AnswerSheetError.InvalidFormat;
            }

            if (letters.Length > MaxQuestions)
            {
                return AnswerSheetError.TooManyQuestions;
            }

            answers = letters;

            return AnswerSheetError.None;
        }

        private static AnswerSheetError TryParseNumbered(string text, out string answers)
        {
            answers = null;
            MatchCollection matches = NumberedAnswer.Matches(text);
            string leftover = NumberedAnswer.Replace(text, string.Empty);

            if (matches.Count == 0 || !leftover.All(IsSeparator))
            {
                return AnswerSheetError.InvalidFormat;
            }

            var answersByQuestion = new Dictionary<int, char>();

            foreach (Match match in matches)
            {
                if (!int.TryParse(match.Groups[1].Value, out int questionNumber) || questionNumber < 1)
                {
                    return AnswerSheetError.InvalidFormat;
                }

                if (questionNumber > MaxQuestions)
                {
                    return AnswerSheetError.TooManyQuestions;
                }

                if (!answersByQuestion.TryAdd(questionNumber, match.Groups[2].Value[0]))
                {
                    return AnswerSheetError.DuplicateQuestion;
                }
            }

            char[] sheet = Enumerable.Repeat(Unanswered, answersByQuestion.Keys.Max()).ToArray();

            foreach (KeyValuePair<int, char> answer in answersByQuestion)
            {
                sheet[answer.Key - 1] = answer.Value;
            }

            answers = new string(sheet);

            return AnswerSheetError.None;
        }

        private static bool IsAsciiDigit(char character) => character >= '0' && character <= '9';
        private static bool IsAsciiLetter(char character) => character >= 'a' && character <= 'z';

        private static bool IsSeparator(char character) =>
            char.IsWhiteSpace(character) || character == ',' || character == ';';
    }
}
