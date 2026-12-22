// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Models.TelegramUsers.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.ParentStudentRelationships
{
    public partial class ParentStudentRelationshipService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<ParentStudentRelationship> ReturningParentStudentRelationshipFunction();
        private delegate IQueryable<ParentStudentRelationship> ReturningQueryableParentStudentRelationshipFunction();

        private async ValueTask<ParentStudentRelationship> TryCatch(ReturningParentStudentRelationshipFunction returningParentStudentRelationshipFunction)
        {
            try
            {
                return await returningParentStudentRelationshipFunction();
            }
            catch (NullParentStudentRelationshipException nullParentStudentRelationshipException)
            {
                throw CreateAndLogValidationException(nullParentStudentRelationshipException);
            }
            catch (InvalidParentStudentRelationshipException invalidParentStudentRelationshipException)
            {
                throw CreateAndLogValidationException(invalidParentStudentRelationshipException);
            }
            catch (NotFoundParentStudentRelationshipException notFoundParentStudentRelationshipException)
            {
                throw CreateAndLogValidationException(notFoundParentStudentRelationshipException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsParentStudentRelationshipException =
                    new AlreadyExistsParentStudentRelationshipException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsParentStudentRelationshipException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedParentStudentRelationshipStorageException =
                    new FailedParentStudentRelationshipStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedParentStudentRelationshipStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedParentStudentRelationshipStorageException =
                    new FailedParentStudentRelationshipStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedParentStudentRelationshipStorageException);
            }
            catch (Exception exception)
            {
                var failedParentStudentRelationshipServiceException =
                    new FailedParentStudentRelationshipServiceException(exception);

                throw CreateAndLogServiceException(failedParentStudentRelationshipServiceException);
            }
        }

        private IQueryable<ParentStudentRelationship> TryCatch(
            ReturningQueryableParentStudentRelationshipFunction returningQueryableParentStudentRelationshipFunction)
        {
            try
            {
                return returningQueryableParentStudentRelationshipFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedParentStudentRelationshipStorageException =
                    new FailedParentStudentRelationshipStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedParentStudentRelationshipStorageException);
            }
            catch (Exception exception)
            {
                var failedParentStudentRelationshipServiceException =
                    new FailedParentStudentRelationshipServiceException(exception);

                throw CreateAndLogServiceException(failedParentStudentRelationshipServiceException);
            }
        }

        private ParentStudentRelationshipValidationException CreateAndLogValidationException(Exception exception)
        {
            var parentStudentRelationshipValidationException = new ParentStudentRelationshipValidationException(exception);
            this.loggingBroker.LogError(parentStudentRelationshipValidationException);

            return parentStudentRelationshipValidationException;
        }

        private ParentStudentRelationshipDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var parentStudentRelationshipDependencyException = new ParentStudentRelationshipDependencyException(exception);
            this.loggingBroker.LogError(parentStudentRelationshipDependencyException);

            return parentStudentRelationshipDependencyException;
        }

        private ParentStudentRelationshipDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var parentStudentRelationshipDependencyException = new ParentStudentRelationshipDependencyException(exception);
            this.loggingBroker.LogCritical(parentStudentRelationshipDependencyException);

            return parentStudentRelationshipDependencyException;
        }

        private ParentStudentRelationshipServiceException CreateAndLogServiceException(Xeption exception)
        {
            var parentStudentRelationshipServiceException = new ParentStudentRelationshipServiceException(exception);
            this.loggingBroker.LogError(parentStudentRelationshipServiceException);

            return parentStudentRelationshipServiceException;
        }
    }
}
