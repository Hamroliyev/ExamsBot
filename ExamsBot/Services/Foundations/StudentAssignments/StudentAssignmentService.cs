// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Assignments;

namespace ExamsBot.Services.Foundations.StudentAssignments
{
    public partial class StudentAssignmentService : IStudentAssignmentService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public StudentAssignmentService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<StudentAssignment> AddStudentAssignmentAsync(StudentAssignment studentAssignment) =>
            TryCatch(async () =>
            {
                ValidateStudentAssignmentOnAdd(studentAssignment);

                return await this.storageBroker.InsertStudentAssignmentAsync(studentAssignment);
            });

        public IQueryable<StudentAssignment> RetrieveAllStudentAssignments() =>
            TryCatch(() => this.storageBroker.SelectAllStudentAssignments());

        public ValueTask<StudentAssignment> RetrieveStudentAssignmentByIdAsync(Guid studentAssignmentId) =>
            TryCatch(async () =>
            {
                ValidateStudentAssignmentId(studentAssignmentId);

                StudentAssignment maybeStudentAssignment =
                    await this.storageBroker.SelectStudentAssignmentByIdAsync(studentAssignmentId);

                ValidateStorageStudentAssignment(maybeStudentAssignment, studentAssignmentId);

                return maybeStudentAssignment;
            });

        public ValueTask<StudentAssignment> ModifyStudentAssignmentAsync(StudentAssignment studentAssignment) =>
            TryCatch(async () =>
            {
                ValidateStudentAssignmentOnModify(studentAssignment);

                StudentAssignment maybeStudentAssignment =
                    await this.storageBroker.SelectStudentAssignmentByIdAsync(studentAssignment.AssignmentId);

                ValidateStorageStudentAssignment(maybeStudentAssignment, studentAssignment.AssignmentId);

                return await this.storageBroker.UpdateStudentAssignmentAsync(studentAssignment);
            });

        public ValueTask<StudentAssignment> RemoveStudentAssignmentAsync(StudentAssignment studentAssignment) =>
            TryCatch(async () =>
            {
                ValidateStudentAssignmentIsNotNull(studentAssignment);
                ValidateStudentAssignmentId(studentAssignment.AssignmentId);

                StudentAssignment maybeStudentAssignment =
                    await this.storageBroker.SelectStudentAssignmentByIdAsync(studentAssignment.AssignmentId);

                ValidateStorageStudentAssignment(maybeStudentAssignment, studentAssignment.AssignmentId);

                return await this.storageBroker.DeleteStudentAssignmentAsync(maybeStudentAssignment);
            });
    }
}
