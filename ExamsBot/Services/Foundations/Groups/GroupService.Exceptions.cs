// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Groups;
using ExamsBot.Models.Groups.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.Groups
{
    public partial class GroupService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<Group> ReturningGroupFunction();
        private delegate IQueryable<Group> ReturningQueryableGroupFunction();

        private async ValueTask<Group> TryCatch(ReturningGroupFunction returningGroupFunction)
        {
            try
            {
                return await returningGroupFunction();
            }
            catch (NullGroupException nullGroupException)
            {
                throw CreateAndLogValidationException(nullGroupException);
            }
            catch (InvalidGroupException invalidGroupException)
            {
                throw CreateAndLogValidationException(invalidGroupException);
            }
            catch (NotFoundGroupException notFoundGroupException)
            {
                throw CreateAndLogValidationException(notFoundGroupException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsGroupException =
                    new AlreadyExistsGroupException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsGroupException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedGroupStorageException =
                    new FailedGroupStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedGroupStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedGroupStorageException =
                    new FailedGroupStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedGroupStorageException);
            }
            catch (Exception exception)
            {
                var failedGroupServiceException =
                    new FailedGroupServiceException(exception);

                throw CreateAndLogServiceException(failedGroupServiceException);
            }
        }

        private IQueryable<Group> TryCatch(
            ReturningQueryableGroupFunction returningQueryableGroupFunction)
        {
            try
            {
                return returningQueryableGroupFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedGroupStorageException =
                    new FailedGroupStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedGroupStorageException);
            }
            catch (Exception exception)
            {
                var failedGroupServiceException =
                    new FailedGroupServiceException(exception);

                throw CreateAndLogServiceException(failedGroupServiceException);
            }
        }

        private GroupValidationException CreateAndLogValidationException(Exception exception)
        {
            var groupValidationException = new GroupValidationException(exception);
            this.loggingBroker.LogError(groupValidationException);

            return groupValidationException;
        }

        private GroupDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var groupDependencyException = new GroupDependencyException(exception);
            this.loggingBroker.LogError(groupDependencyException);

            return groupDependencyException;
        }

        private GroupDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var groupDependencyException = new GroupDependencyException(exception);
            this.loggingBroker.LogCritical(groupDependencyException);

            return groupDependencyException;
        }

        private GroupServiceException CreateAndLogServiceException(Xeption exception)
        {
            var groupServiceException = new GroupServiceException(exception);
            this.loggingBroker.LogError(groupServiceException);

            return groupServiceException;
        }
    }
}
