// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;

namespace ExamsBot.Services.Foundations.Attendances
{
    public interface IAttendanceService
    {
        ValueTask<Attendance> AddAttendanceAsync(Attendance attendance);
        IQueryable<Attendance> RetrieveAllAttendances();
        ValueTask<Attendance> RetrieveAttendanceByIdAsync(Guid attendanceId);
        ValueTask<Attendance> ModifyAttendanceAsync(Attendance attendance);
        ValueTask<Attendance> RemoveAttendanceAsync(Attendance attendance);
    }
}
