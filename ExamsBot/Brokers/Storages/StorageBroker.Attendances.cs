// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Attendance> Attendances { get; set; }

        public async ValueTask<Attendance> InsertAttendanceAsync(Attendance attendance) =>
            await InsertAsync(attendance);

        public IQueryable<Attendance> SelectAllAttendances() =>
            SelectAll<Attendance>();

        public async ValueTask<Attendance> SelectAttendanceByIdAsync(Guid attendanceId) =>
            await SelectAsync<Attendance>(attendanceId);

        public async ValueTask<Attendance> UpdateAttendanceAsync(Attendance attendance) =>
            await UpdateAsync(attendance);

        public async ValueTask<Attendance> DeleteAttendanceAsync(Attendance attendance) =>
            await DeleteAsync(attendance);
    }
}
