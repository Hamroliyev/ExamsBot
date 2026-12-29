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

namespace ExamsBot.Services.Processings.Results
{
    public interface IResultProcessingService
    {
        ValueTask<Result> SubmitAnswersAsync(Exam exam, StudentAssignment studentAssignment, string studentAnswers);
        IQueryable<Result> RetrieveAllResults();
        ValueTask<Result> RetrieveResultAsync(Guid studentId, Guid examId);
        ValueTask<List<Result>> RetrieveResultsByExamIdAsync(Guid examId);
        ValueTask<Result> RetrieveResultByIdAsync(Guid resultId);
        ValueTask<Result> SetTeacherCommentAsync(Result result, string comment, Guid teacherId);
        ValueTask<List<Result>> RetrieveRecentResultsByStudentIdAsync(Guid studentId, int count);
        ValueTask<List<Result>> RetrieveResultsByStudentIdSinceAsync(Guid studentId, DateTime since);
    }
}
