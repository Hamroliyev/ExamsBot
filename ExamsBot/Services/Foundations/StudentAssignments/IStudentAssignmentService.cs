// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;

namespace ExamsBot.Services.Foundations.StudentAssignments
{
    public interface IStudentAssignmentService
    {
        ValueTask<StudentAssignment> AddStudentAssignmentAsync(StudentAssignment studentAssignment);
        IQueryable<StudentAssignment> RetrieveAllStudentAssignments();
        ValueTask<StudentAssignment> RetrieveStudentAssignmentByIdAsync(Guid studentAssignmentId);
        ValueTask<StudentAssignment> ModifyStudentAssignmentAsync(StudentAssignment studentAssignment);
        ValueTask<StudentAssignment> RemoveStudentAssignmentAsync(StudentAssignment studentAssignment);
    }
}
