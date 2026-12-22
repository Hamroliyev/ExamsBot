// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Exams;

namespace ExamsBot.Services.Processings.Exams
{
    public interface IExamProcessingService
    {
        ValueTask<Exam> CreateExamAsync(Guid teacherId, string examName, string answerKey, Guid? groupId);
        IQueryable<Exam> RetrieveAllExams();
        ValueTask<List<Exam>> RetrieveRecentExamsByTeacherIdAsync(Guid teacherId, int count);
        ValueTask<List<Exam>> RetrieveExamsByIdsAsync(IEnumerable<Guid> examIds);
        ValueTask<Exam> RetrieveExamByIdAsync(Guid examId);
        ValueTask<Exam> RetrieveOpenExamByTestKeyAsync(string testKey);
        ValueTask<Exam> CloseExamAsync(Guid examId);
        bool IsOpen(Exam exam);
    }
}
