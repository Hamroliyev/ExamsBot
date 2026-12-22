// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.GroupStudents.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.GroupStudents
{
    public partial class GroupStudentService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<GroupStudent> ReturningGroupStudentFunction();
        private delegate IQueryable<GroupStudent> ReturningQueryableGroupStudentFunction();

        private async ValueTask<GroupStudent> TryCatch(ReturningGroupStudentFunction returningGroupStudentFunction)
        {
            try
            {
                return await returningGroupStudentFunction();
            }
            catch (NullGroupStudentException nullGroupStudentException)
            {
                throw CreateAndLogValidationException(nullGroupStudentException);
            }
            catch (InvalidGroupStudentException invalidGroupStudentException)
            {
                throw CreateAndLogValidationException(invalidGroupStudentException);
            }
            catch (NotFoundGroupStudentException notFoundGroupStudentException)
            {
                throw CreateAndLogValidationException(notFoundGroupStudentException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsGroupStudentException =
                    new AlreadyExistsGroupStudentException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsGroupStudentException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedGroupStudentStorageException =
                    new FailedGroupStudentStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedGroupStudentStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedGroupStudentStorageException =
                    new FailedGroupStudentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedGroupStudentStorageException);
            }
            catch (Exception exception)
            {
                var failedGroupStudentServiceException =
                    new FailedGroupStudentServiceException(exception);

                throw CreateAndLogServiceException(failedGroupStudentServiceException);
            }
        }

        private IQueryable<GroupStudent> TryCatch(
            ReturningQueryableGroupStudentFunction returningQueryableGroupStudentFunction)
        {
            try
            {
                return returningQueryableGroupStudentFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedGroupStudentStorageException =
                    new FailedGroupStudentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedGroupStudentStorageException);
            }
            catch (Exception exception)
            {
                var failedGroupStudentServiceException =
                    new FailedGroupStudentServiceException(exception);

                throw CreateAndLogServiceException(failedGroupStudentServiceException);
            }
        }

        private GroupStudentValidationException CreateAndLogValidationException(Exception exception)
        {
            var groupStudentValidationException = new GroupStudentValidationException(exception);
            this.loggingBroker.LogError(groupStudentValidationException);

            return groupStudentValidationException;
        }

        private GroupStudentDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var groupStudentDependencyException = new GroupStudentDependencyException(exception);
            this.loggingBroker.LogError(groupStudentDependencyException);

            return groupStudentDependencyException;
        }

        private GroupStudentDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var groupStudentDependencyException = new GroupStudentDependencyException(exception);
            this.loggingBroker.LogCritical(groupStudentDependencyException);

            return groupStudentDependencyException;
        }

        private GroupStudentServiceException CreateAndLogServiceException(Xeption exception)
        {
            var groupStudentServiceException = new GroupStudentServiceException(exception);
            this.loggingBroker.LogError(groupStudentServiceException);

            return groupStudentServiceException;
        }
    }
}
