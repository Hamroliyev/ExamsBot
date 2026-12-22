// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Assignments.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.StudentAssignments
{
    public partial class StudentAssignmentService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<StudentAssignment> ReturningStudentAssignmentFunction();
        private delegate IQueryable<StudentAssignment> ReturningQueryableStudentAssignmentFunction();

        private async ValueTask<StudentAssignment> TryCatch(ReturningStudentAssignmentFunction returningStudentAssignmentFunction)
        {
            try
            {
                return await returningStudentAssignmentFunction();
            }
            catch (NullAssignmentException nullAssignmentException)
            {
                throw CreateAndLogValidationException(nullAssignmentException);
            }
            catch (InvalidAssignmentException invalidAssignmentException)
            {
                throw CreateAndLogValidationException(invalidAssignmentException);
            }
            catch (NotFoundAssignmentException notFoundAssignmentException)
            {
                throw CreateAndLogValidationException(notFoundAssignmentException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsAssignmentException =
                    new AlreadyExistsAssignmentException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsAssignmentException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedAssignmentStorageException =
                    new FailedAssignmentStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedAssignmentStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedAssignmentStorageException =
                    new FailedAssignmentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAssignmentStorageException);
            }
            catch (Exception exception)
            {
                var failedAssignmentServiceException =
                    new FailedAssignmentServiceException(exception);

                throw CreateAndLogServiceException(failedAssignmentServiceException);
            }
        }

        private IQueryable<StudentAssignment> TryCatch(
            ReturningQueryableStudentAssignmentFunction returningQueryableStudentAssignmentFunction)
        {
            try
            {
                return returningQueryableStudentAssignmentFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedAssignmentStorageException =
                    new FailedAssignmentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAssignmentStorageException);
            }
            catch (Exception exception)
            {
                var failedAssignmentServiceException =
                    new FailedAssignmentServiceException(exception);

                throw CreateAndLogServiceException(failedAssignmentServiceException);
            }
        }

        private AssignmentValidationException CreateAndLogValidationException(Exception exception)
        {
            var studentAssignmentValidationException = new AssignmentValidationException(exception);
            this.loggingBroker.LogError(studentAssignmentValidationException);

            return studentAssignmentValidationException;
        }

        private AssignmentDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var studentAssignmentDependencyException = new AssignmentDependencyException(exception);
            this.loggingBroker.LogError(studentAssignmentDependencyException);

            return studentAssignmentDependencyException;
        }

        private AssignmentDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var studentAssignmentDependencyException = new AssignmentDependencyException(exception);
            this.loggingBroker.LogCritical(studentAssignmentDependencyException);

            return studentAssignmentDependencyException;
        }

        private AssignmentServiceException CreateAndLogServiceException(Xeption exception)
        {
            var studentAssignmentServiceException = new AssignmentServiceException(exception);
            this.loggingBroker.LogError(studentAssignmentServiceException);

            return studentAssignmentServiceException;
        }
    }
}
