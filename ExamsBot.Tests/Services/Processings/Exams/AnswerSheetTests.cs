// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using ExamsBot.Services.Processings.Exams;
using Xunit;

namespace ExamsBot.Tests.Services.Processings.Exams
{
    public class AnswerSheetTests
    {
        [Theory]
        [InlineData("abcd", "abcd")]
        [InlineData("ABCD", "abcd")]
        [InlineData(" a b, c; d ", "abcd")]
        [InlineData("1a2b3c4d", "abcd")]
        [InlineData("1-a 2-b 3-c 4-d", "abcd")]
        [InlineData("1.A, 2.B, 3.C, 4.D", "abcd")]
        [InlineData("2b1a4d3c", "abcd")]
        [InlineData("9a10b11c", "--------abc")]
        [InlineData("авсд", "abcd")] // Cyrillic look-alikes
        public void ShouldParseKeyOrSubmissionInput(string input, string expected)
        {
            AnswerSheetError error =
                AnswerSheet.TryParseSubmission(input, expected.Length, out string answers);

            Assert.Equal(AnswerSheetError.None, error);
            Assert.Equal(expected, answers);
        }

        [Theory]
        [InlineData("", AnswerSheetError.Empty)]
        [InlineData("   ", AnswerSheetError.Empty)]
        [InlineData("ab?d", AnswerSheetError.InvalidFormat)]
        [InlineData("1a 2", AnswerSheetError.InvalidFormat)]
        [InlineData("0a", AnswerSheetError.InvalidFormat)]
        [InlineData("1a1b", AnswerSheetError.DuplicateQuestion)]
        [InlineData("101a", AnswerSheetError.TooManyQuestions)]
        [InlineData("1a3c", AnswerSheetError.IncompleteKey)]
        public void ShouldRejectInvalidKey(string input, AnswerSheetError expectedError)
        {
            AnswerSheetError error = AnswerSheet.TryParseKey(input, out string answerKey);

            Assert.Equal(expectedError, error);
            Assert.Null(answerKey);
        }

        [Fact]
        public void ShouldRejectKeyLongerThanMaxQuestions()
        {
            string input = new string('a', AnswerSheet.MaxQuestions + 1);

            AnswerSheetError error = AnswerSheet.TryParseKey(input, out string _);

            Assert.Equal(AnswerSheetError.TooManyQuestions, error);
        }

        [Theory]
        [InlineData("abc")]      // plain form must answer every question
        [InlineData("abcde")]    // more answers than questions
        [InlineData("5a")]       // question number beyond the exam
        public void ShouldRejectSubmissionThatDoesNotFitExam(string input)
        {
            AnswerSheetError error = AnswerSheet.TryParseSubmission(input, 4, out string answers);

            Assert.Equal(AnswerSheetError.CountMismatch, error);
            Assert.Null(answers);
        }

        [Fact]
        public void ShouldLeaveSkippedQuestionsUnansweredInNumberedSubmission()
        {
            AnswerSheetError error = AnswerSheet.TryParseSubmission("1a 3c", 5, out string answers);

            Assert.Equal(AnswerSheetError.None, error);
            Assert.Equal("a-c--", answers);
        }

        [Fact]
        public void ShouldScoreAnswers()
        {
            AnswerSheetScore score = AnswerSheet.Score(answerKey: "abcda", studentAnswers: "abd-a");

            Assert.Equal(5, score.TotalQuestions);
            Assert.Equal(3, score.CorrectCount);
            Assert.Equal(2, score.WrongCount);
            Assert.Equal(60m, score.ScorePercentage);
            Assert.Equal(new[] { 3, 4 }, score.WrongQuestionNumbers);
        }

        [Fact]
        public void ShouldRoundScorePercentageToTwoDecimals()
        {
            AnswerSheetScore score = AnswerSheet.Score(answerKey: "abc", studentAnswers: "abd");

            Assert.Equal(66.67m, score.ScorePercentage);
        }
    }
}
