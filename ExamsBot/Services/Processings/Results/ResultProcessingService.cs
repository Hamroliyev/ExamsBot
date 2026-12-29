// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Results;
using ExamsBot.Services.Foundations.Results;
using ExamsBot.Services.Processings.Exams;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Results
{
    public class ResultProcessingService : IResultProcessingService
    {
        private const decimal PassingScore = 60;

        private readonly IResultService resultService;

        public ResultProcessingService(IResultService resultService)
        {
            this.resultService = resultService;
        }

        public async ValueTask<Result> SubmitAnswersAsync(
            Exam exam,
            StudentAssignment studentAssignment,
            string studentAnswers)
        {
            AnswerSheetScore score = AnswerSheet.Score(exam.CorrectAnswers, studentAnswers);
            DateTime now = DateTime.UtcNow;

            Result maybeResult =
                await RetrieveResultAsync(studentAssignment.StudentId, exam.ExamId);

            if (maybeResult is null)
            {
                var result = new Result
                {
                    ResultId = Guid.NewGuid(),
                    AssignmentId = studentAssignment.AssignmentId,
                    StudentId = studentAssignment.StudentId,
                    ExamId = exam.ExamId,
                    AttemptsCount = 1,
                    BestAttemptScore = score.ScorePercentage,
                    AverageAttemptScore = score.ScorePercentage,
                    FirstAttemptAt = now,
                    Status = ResultStatus.Graded,
                    CreatedAt = now
                };

                ApplyScore(result, score, studentAnswers, exam, now);

                return await this.resultService.AddResultAsync(result);
            }

            decimal previousTotal = maybeResult.AverageAttemptScore * maybeResult.AttemptsCount;
            maybeResult.AttemptsCount++;

            maybeResult.AverageAttemptScore = Math.Round(
                (previousTotal + score.ScorePercentage) / maybeResult.AttemptsCount, 2);

            // The best attempt is the one that counts
            if (score.ScorePercentage > maybeResult.BestAttemptScore)
            {
                maybeResult.BestAttemptScore = score.ScorePercentage;
                ApplyScore(maybeResult, score, studentAnswers, exam, now);
            }

            maybeResult.LastAttemptAt = now;
            maybeResult.UpdatedAt = now;

            return await this.resultService.ModifyResultAsync(maybeResult);
        }

        public IQueryable<Result> RetrieveAllResults() =>
            this.resultService.RetrieveAllResults();

        public async ValueTask<Result> RetrieveResultAsync(Guid studentId, Guid examId) =>
            await this.resultService.RetrieveAllResults()
                .FirstOrDefaultAsync(result =>
                    result.StudentId == studentId && result.ExamId == examId);

        public async ValueTask<List<Result>> RetrieveResultsByExamIdAsync(Guid examId) =>
            await this.resultService.RetrieveResultsByExamIdAsync(examId)
                .OrderByDescending(result => result.CorrectCount)
                .ThenBy(result => result.SubmittedAt)
                .ToListAsync();

        public async ValueTask<List<Result>> RetrieveRecentResultsByStudentIdAsync(
            Guid studentId,
            int count)
        {
            return await this.resultService.RetrieveResultsByStudentIdAsync(studentId)
                .OrderByDescending(result => result.SubmittedAt)
                .Take(count)
                .ToListAsync();
        }

        public async ValueTask<List<Result>> RetrieveResultsByStudentIdSinceAsync(
            Guid studentId,
            DateTime since)
        {
            return await this.resultService.RetrieveResultsByStudentIdAsync(studentId)
                .Where(result => result.SubmittedAt >= since)
                .OrderBy(result => result.SubmittedAt)
                .ToListAsync();
        }

        public async ValueTask<Result> RetrieveResultByIdAsync(Guid resultId) =>
            await this.resultService.RetrieveAllResults()
                .FirstOrDefaultAsync(result => result.ResultId == resultId);

        public async ValueTask<Result> SetTeacherCommentAsync(
            Result result,
            string comment,
            Guid teacherId)
        {
            DateTime now = DateTime.UtcNow;
            result.TeacherComment = comment;
            result.CommentedByTeacherId = teacherId;
            result.CommentedAt = now;
            result.UpdatedAt = now;

            return await this.resultService.ModifyResultAsync(result);
        }

        private static void ApplyScore(
            Result result,
            AnswerSheetScore score,
            string studentAnswers,
            Exam exam,
            DateTime submittedAt)
        {
            result.StudentAnswers = studentAnswers;
            result.CorrectCount = score.CorrectCount;
            result.WrongCount = score.WrongCount;
            result.TotalQuestions = score.TotalQuestions;
            result.ScorePercentage = score.ScorePercentage;
            result.Grade = CalculateGrade(score.ScorePercentage);
            result.IsPassed = score.ScorePercentage >= PassingScore;
            result.SubmittedAt = submittedAt;
            result.LastAttemptAt = submittedAt;
            result.IsLateSubmission = exam.Deadline is not null && submittedAt > exam.Deadline;
        }

        private static string CalculateGrade(decimal score) => score switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
    }
}
