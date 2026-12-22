// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Attendances;

namespace ExamsBot.Services.Foundations.Attendances
{
    public partial class AttendanceService : IAttendanceService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AttendanceService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Attendance> AddAttendanceAsync(Attendance attendance) =>
            TryCatch(async () =>
            {
                ValidateAttendanceOnAdd(attendance);

                return await this.storageBroker.InsertAttendanceAsync(attendance);
            });

        public IQueryable<Attendance> RetrieveAllAttendances() =>
            TryCatch(() => this.storageBroker.SelectAllAttendances());

        public ValueTask<Attendance> RetrieveAttendanceByIdAsync(Guid attendanceId) =>
            TryCatch(async () =>
            {
                ValidateAttendanceId(attendanceId);

                Attendance maybeAttendance =
                    await this.storageBroker.SelectAttendanceByIdAsync(attendanceId);

                ValidateStorageAttendance(maybeAttendance, attendanceId);

                return maybeAttendance;
            });

        public ValueTask<Attendance> ModifyAttendanceAsync(Attendance attendance) =>
            TryCatch(async () =>
            {
                ValidateAttendanceOnModify(attendance);

                Attendance maybeAttendance =
                    await this.storageBroker.SelectAttendanceByIdAsync(attendance.AttendanceId);

                ValidateStorageAttendance(maybeAttendance, attendance.AttendanceId);

                return await this.storageBroker.UpdateAttendanceAsync(attendance);
            });

        public ValueTask<Attendance> RemoveAttendanceAsync(Attendance attendance) =>
            TryCatch(async () =>
            {
                ValidateAttendanceIsNotNull(attendance);
                ValidateAttendanceId(attendance.AttendanceId);

                Attendance maybeAttendance =
                    await this.storageBroker.SelectAttendanceByIdAsync(attendance.AttendanceId);

                ValidateStorageAttendance(maybeAttendance, attendance.AttendanceId);

                return await this.storageBroker.DeleteAttendanceAsync(maybeAttendance);
            });
    }
}
