// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Exams;
using ExamsBot.Services.Foundations.StudentAssignments;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.StudentAssignments
{
    public class StudentAssignmentProcessingService : IStudentAssignmentProcessingService
    {
        private readonly IStudentAssignmentService studentAssignmentService;

        public StudentAssignmentProcessingService(IStudentAssignmentService studentAssignmentService)
        {
            this.studentAssignmentService = studentAssignmentService;
        }

        public async ValueTask<StudentAssignment> RetrieveOrAddStudentAssignmentAsync(
            Exam exam,
            Guid studentId)
        {
            StudentAssignment maybeAssignment =
                await this.studentAssignmentService.RetrieveAllStudentAssignments()
                    .FirstOrDefaultAsync(assignment =>
                        assignment.ExamId == exam.ExamId && assignment.StudentId == studentId);

            if (maybeAssignment is not null)
            {
                return maybeAssignment;
            }

            return await this.studentAssignmentService.AddStudentAssignmentAsync(
                new StudentAssignment
                {
                    AssignmentId = Guid.NewGuid(),
                    StudentId = studentId,
                    ExamId = exam.ExamId,
                    AssignedByTeacherId = exam.CreatedByTeacherId,
                    Status = AssignmentStatus.Assigned,
                    TestKey = exam.TestKey,
                    MaxAttemptsAllowed = exam.MaxAttemptsAllowed,
                    AssignedAt = DateTime.UtcNow
                });
        }

        public async ValueTask AssignExamToStudentsAsync(Exam exam, IEnumerable<Guid> studentIds)
        {
            foreach (Guid studentId in studentIds.Distinct())
            {
                await RetrieveOrAddStudentAssignmentAsync(exam, studentId);
            }
        }

        public async ValueTask<StudentAssignment> MarkStudentAssignmentAsGradedAsync(
            StudentAssignment studentAssignment)
        {
            DateTime now = DateTime.UtcNow;
            studentAssignment.AttemptsUsed++;
            studentAssignment.Status = AssignmentStatus.Graded;
            studentAssignment.StartedAt ??= now;
            studentAssignment.SubmittedAt = now;
            studentAssignment.CompletedAt = now;

            return await this.studentAssignmentService
                .ModifyStudentAssignmentAsync(studentAssignment);
        }

        public async ValueTask<int> CountStudentAssignmentsByExamIdAsync(Guid examId) =>
            await this.studentAssignmentService.RetrieveAllStudentAssignments()
                .CountAsync(assignment => assignment.ExamId == examId);

        public async ValueTask<List<StudentAssignment>> RetrieveStudentAssignmentsByExamIdAsync(
            Guid examId)
        {
            return await this.studentAssignmentService.RetrieveAllStudentAssignments()
                .Where(assignment => assignment.ExamId == examId)
                .ToListAsync();
        }

        public async ValueTask<List<StudentAssignment>> RetrieveStudentAssignmentsByStudentIdAsync(
            Guid studentId)
        {
            return await this.studentAssignmentService.RetrieveAllStudentAssignments()
                .Where(assignment => assignment.StudentId == studentId)
                .ToListAsync();
        }
    }
}
