// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;
using ExamsBot.Services.Foundations.Attendances;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Attendances
{
    public class AttendanceProcessingService : IAttendanceProcessingService
    {
        private readonly IAttendanceService attendanceService;

        public AttendanceProcessingService(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }

        public IQueryable<Attendance> RetrieveAllAttendances() =>
            this.attendanceService.RetrieveAllAttendances();

        public async ValueTask<List<Attendance>> RetrieveAttendancesByLessonAsync(
            Guid groupId,
            DateTime lessonDate)
        {
            DateTime date = lessonDate.Date;

            return await this.attendanceService.RetrieveAllAttendances()
                .Where(attendance => attendance.GroupId == groupId && attendance.LessonDate == date)
                .ToListAsync();
        }

        public async ValueTask<List<Attendance>> RetrieveAttendancesByStudentIdAsync(
            Guid studentId,
            DateTime from,
            DateTime to)
        {
            DateTime fromDate = from.Date;
            DateTime toDate = to.Date;

            return await this.attendanceService.RetrieveAllAttendances()
                .Where(attendance => attendance.StudentId == studentId
                    && attendance.LessonDate >= fromDate
                    && attendance.LessonDate <= toDate)
                .OrderBy(attendance => attendance.LessonDate)
                .ToListAsync();
        }

        public async ValueTask<List<Attendance>> RetrieveAttendancesByGroupIdAsync(
            Guid groupId,
            DateTime from,
            DateTime to)
        {
            DateTime fromDate = from.Date;
            DateTime toDate = to.Date;

            return await this.attendanceService.RetrieveAllAttendances()
                .Where(attendance => attendance.GroupId == groupId
                    && attendance.LessonDate >= fromDate
                    && attendance.LessonDate <= toDate)
                .OrderBy(attendance => attendance.LessonDate)
                .ToListAsync();
        }

        public async ValueTask<List<Guid>> SaveLessonAttendanceAsync(
            Guid groupId,
            DateTime lessonDate,
            IEnumerable<Guid> studentIds,
            ISet<Guid> absentStudentIds,
            Guid markedById)
        {
            DateTime date = lessonDate.Date;

            Dictionary<Guid, Attendance> existingByStudentId =
                (await RetrieveAttendancesByLessonAsync(groupId, date))
                    .ToDictionary(attendance => attendance.StudentId);

            var becameAbsent = new List<Guid>();

            foreach (Guid studentId in studentIds.Distinct())
            {
                bool isPresent = !absentStudentIds.Contains(studentId);
                DateTime now = DateTime.UtcNow;

                if (!existingByStudentId.TryGetValue(studentId, out Attendance existing))
                {
                    await this.attendanceService.AddAttendanceAsync(new Attendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        GroupId = groupId,
                        StudentId = studentId,
                        LessonDate = date,
                        IsPresent = isPresent,
                        MarkedById = markedById,
                        CreatedAt = now
                    });

                    if (!isPresent)
                    {
                        becameAbsent.Add(studentId);
                    }
                }
                else if (existing.IsPresent != isPresent)
                {
                    existing.IsPresent = isPresent;
                    existing.MarkedById = markedById;
                    existing.UpdatedAt = now;
                    await this.attendanceService.ModifyAttendanceAsync(existing);

                    if (!isPresent)
                    {
                        becameAbsent.Add(studentId);
                    }
                }
            }

            return becameAbsent;
        }
    }
}
