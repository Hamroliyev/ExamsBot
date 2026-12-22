// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Exams;

namespace ExamsBot.Services.Processings.StudentAssignments
{
    public interface IStudentAssignmentProcessingService
    {
        ValueTask<StudentAssignment> RetrieveOrAddStudentAssignmentAsync(Exam exam, Guid studentId);
        ValueTask AssignExamToStudentsAsync(Exam exam, IEnumerable<Guid> studentIds);
        ValueTask<StudentAssignment> MarkStudentAssignmentAsGradedAsync(StudentAssignment studentAssignment);
        ValueTask<int> CountStudentAssignmentsByExamIdAsync(Guid examId);
        ValueTask<List<StudentAssignment>> RetrieveStudentAssignmentsByExamIdAsync(Guid examId);
        ValueTask<List<StudentAssignment>> RetrieveStudentAssignmentsByStudentIdAsync(Guid studentId);
    }
}
