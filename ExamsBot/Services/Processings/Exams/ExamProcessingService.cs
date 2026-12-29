// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ExamsBot.Models.Exams;
using ExamsBot.Services.Foundations.Exams;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Exams
{
    public class ExamProcessingService : IExamProcessingService
    {
        private readonly IExamService examService;

        public ExamProcessingService(IExamService examService)
        {
            this.examService = examService;
        }

        public async ValueTask<Exam> CreateExamAsync(
            Guid teacherId,
            string examName,
            string answerKey,
            Guid? groupId)
        {
            DateTime now = DateTime.UtcNow;

            var exam = new Exam
            {
                ExamId = Guid.NewGuid(),
                ExamName = examName,
                QuestionCount = answerKey.Length,
                CorrectAnswers = answerKey,
                TestKey = await GenerateUniqueTestKeyAsync(),
                KeyGeneratedAt = now,
                IsKeyActive = true,
                Status = ExamStatus.Published,
                CreatedByTeacherId = teacherId,
                GroupId = groupId,
                MaxAttemptsAllowed = 1,
                CreatedDate = now,
                UpdatedDate = now,
                PublishedAt = now
            };

            return await this.examService.AddExamAsync(exam);
        }

        public IQueryable<Exam> RetrieveAllExams() =>
            this.examService.RetrieveAllExams();

        public async ValueTask<List<Exam>> RetrieveRecentExamsByTeacherIdAsync(Guid teacherId, int count) =>
            await this.examService.RetrieveAllExams()
                .Where(exam => exam.CreatedByTeacherId == teacherId)
                .OrderByDescending(exam => exam.CreatedDate)
                .Take(count)
                .ToListAsync();

        public async ValueTask<List<Exam>> RetrieveExamsByIdsAsync(IEnumerable<Guid> examIds)
        {
            List<Guid> ids = examIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<Exam>();
            }

            return await this.examService.RetrieveAllExams()
                .Where(exam => ids.Contains(exam.ExamId))
                .ToListAsync();
        }

        public async ValueTask<Exam> RetrieveExamByIdAsync(Guid examId) =>
            await this.examService.RetrieveAllExams()
                .FirstOrDefaultAsync(exam => exam.ExamId == examId);

        public async ValueTask<Exam> RetrieveOpenExamByTestKeyAsync(string testKey)
        {
            string key = (testKey ?? string.Empty).Trim();

            Exam maybeExam = await this.examService.RetrieveAllExams()
                .FirstOrDefaultAsync(exam => exam.TestKey == key);

            return maybeExam is not null && IsOpen(maybeExam) ? maybeExam : null;
        }

        public async ValueTask<Exam> CloseExamAsync(Guid examId)
        {
            Exam exam = await this.examService.RetrieveExamByIdAsync(examId);
            DateTime now = DateTime.UtcNow;
            exam.Status = ExamStatus.Closed;
            exam.IsKeyActive = false;
            exam.ClosedAt = now;
            exam.UpdatedDate = now;

            return await this.examService.ModifyExamAsync(exam);
        }

        public async ValueTask<Exam> SetDeadlineAsync(Guid examId, DateTime? deadline)
        {
            Exam exam = await this.examService.RetrieveExamByIdAsync(examId);
            exam.Deadline = deadline;
            exam.UpdatedDate = DateTime.UtcNow;

            return await this.examService.ModifyExamAsync(exam);
        }

        public async ValueTask<List<Exam>> RetrieveExpiredExamsAsync(DateTime utcNow) =>
            await this.examService.RetrieveAllExams()
                .Where(exam => exam.Status == ExamStatus.Published
                    && exam.Deadline != null
                    && exam.Deadline <= utcNow)
                .ToListAsync();

        public bool IsOpen(Exam exam) =>
            exam.Status == ExamStatus.Published
                && exam.IsKeyActive
                && (exam.Deadline is null || exam.Deadline > DateTime.UtcNow);

        private async ValueTask<string> GenerateUniqueTestKeyAsync()
        {
            while (true)
            {
                string key = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

                bool isTaken = await this.examService.RetrieveAllExams()
                    .AnyAsync(exam => exam.TestKey == key);

                if (!isTaken)
                {
                    return key;
                }
            }
        }
    }
}
