// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.Attendances.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.Attendances
{
    public partial class AttendanceService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<Attendance> ReturningAttendanceFunction();
        private delegate IQueryable<Attendance> ReturningQueryableAttendanceFunction();

        private async ValueTask<Attendance> TryCatch(ReturningAttendanceFunction returningAttendanceFunction)
        {
            try
            {
                return await returningAttendanceFunction();
            }
            catch (NullAttendanceException nullAttendanceException)
            {
                throw CreateAndLogValidationException(nullAttendanceException);
            }
            catch (InvalidAttendanceException invalidAttendanceException)
            {
                throw CreateAndLogValidationException(invalidAttendanceException);
            }
            catch (NotFoundAttendanceException notFoundAttendanceException)
            {
                throw CreateAndLogValidationException(notFoundAttendanceException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsAttendanceException =
                    new AlreadyExistsAttendanceException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsAttendanceException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedAttendanceStorageException =
                    new FailedAttendanceStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedAttendanceStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedAttendanceStorageException =
                    new FailedAttendanceStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAttendanceStorageException);
            }
            catch (Exception exception)
            {
                var failedAttendanceServiceException =
                    new FailedAttendanceServiceException(exception);

                throw CreateAndLogServiceException(failedAttendanceServiceException);
            }
        }

        private IQueryable<Attendance> TryCatch(
            ReturningQueryableAttendanceFunction returningQueryableAttendanceFunction)
        {
            try
            {
                return returningQueryableAttendanceFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedAttendanceStorageException =
                    new FailedAttendanceStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAttendanceStorageException);
            }
            catch (Exception exception)
            {
                var failedAttendanceServiceException =
                    new FailedAttendanceServiceException(exception);

                throw CreateAndLogServiceException(failedAttendanceServiceException);
            }
        }

        private AttendanceValidationException CreateAndLogValidationException(Exception exception)
        {
            var attendanceValidationException = new AttendanceValidationException(exception);
            this.loggingBroker.LogError(attendanceValidationException);

            return attendanceValidationException;
        }

        private AttendanceDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var attendanceDependencyException = new AttendanceDependencyException(exception);
            this.loggingBroker.LogError(attendanceDependencyException);

            return attendanceDependencyException;
        }

        private AttendanceDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var attendanceDependencyException = new AttendanceDependencyException(exception);
            this.loggingBroker.LogCritical(attendanceDependencyException);

            return attendanceDependencyException;
        }

        private AttendanceServiceException CreateAndLogServiceException(Xeption exception)
        {
            var attendanceServiceException = new AttendanceServiceException(exception);
            this.loggingBroker.LogError(attendanceServiceException);

            return attendanceServiceException;
        }
    }
}
