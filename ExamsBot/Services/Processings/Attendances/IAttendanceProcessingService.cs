// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;

namespace ExamsBot.Services.Processings.Attendances
{
    public interface IAttendanceProcessingService
    {
        IQueryable<Attendance> RetrieveAllAttendances();
        ValueTask<List<Attendance>> RetrieveAttendancesByLessonAsync(Guid groupId, DateTime lessonDate);

        // from and to are inclusive lesson dates
        ValueTask<List<Attendance>> RetrieveAttendancesByStudentIdAsync(
            Guid studentId,
            DateTime from,
            DateTime to);

        ValueTask<List<Attendance>> RetrieveAttendancesByGroupIdAsync(
            Guid groupId,
            DateTime from,
            DateTime to);

        // Saves the whole lesson sheet. Returns the students who became absent with this save
        // (newly marked absent, or changed from present), so they are reported exactly once.
        ValueTask<List<Guid>> SaveLessonAttendanceAsync(
            Guid groupId,
            DateTime lessonDate,
            IEnumerable<Guid> studentIds,
            ISet<Guid> absentStudentIds,
            Guid markedById);
    }
}
