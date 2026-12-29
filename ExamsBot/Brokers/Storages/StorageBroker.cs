// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Linq;
using System.Threading.Tasks;
using EFxceptions;
using ExamsBot.Models.Admin;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Models.Exams;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Notifications;
using ExamsBot.Models.Payments;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.Results;
using ExamsBot.Models.TelegramUsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker : EFxceptionsContext, IStorageBroker
    {
        private readonly IConfiguration configuration;

        public StorageBroker(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async ValueTask<T> InsertAsync<T>(T @object) where T : class
        {
            this.Entry(@object).State = EntityState.Added;
            await this.SaveChangesAsync();
            this.Entry(@object).State = EntityState.Detached;

            return @object;
        }

        public IQueryable<T> SelectAll<T>() where T : class
        {
            return this.Set<T>();
        }

        public async ValueTask<T> SelectAsync<T>(params object[] @objectIds) where T : class
        {
            T @object = await this.FindAsync<T>(@objectIds);

            if (@object is not null)
            {
                this.Entry(@object).State = EntityState.Detached;
            }

            return @object;
        }

        public async ValueTask<T> UpdateAsync<T>(T @object) where T : class
        {
            this.Entry(@object).State = EntityState.Modified;
            await this.SaveChangesAsync();
            this.Entry(@object).State = EntityState.Detached;

            return @object;
        }

        public async ValueTask<T> DeleteAsync<T>(T @object) where T : class
        {
            this.Entry(@object).State = EntityState.Deleted;
            await this.SaveChangesAsync();

            return @object;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = this.configuration
                .GetConnectionString("DefaultConnection");

            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            optionsBuilder.UseSqlite(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            AddTelegramUserConfigurations(modelBuilder);
            AddExamConfigurations(modelBuilder);
            AddStudentAssignmentConfigurations(modelBuilder);
            AddResultConfigurations(modelBuilder);
            AddTelegramUserMessageConfigurations(modelBuilder);
            AddNotificationConfigurations(modelBuilder);
            AddAdminLogConfigurations(modelBuilder);
            AddParentStudentRelationshipConfigurations(modelBuilder);
            AddStudentPerformancePeriodConfigurations(modelBuilder);
            AddSubmissionAttemptConfigurations(modelBuilder);
            AddGroupConfigurations(modelBuilder);
            AddGroupStudentConfigurations(modelBuilder);
            AddAppealConfigurations(modelBuilder);
            AddAttendanceConfigurations(modelBuilder);
            AddPaymentConfigurations(modelBuilder);
            AddLeadConfigurations(modelBuilder);
            AddCenterSettingConfigurations(modelBuilder);
        }

        private static void AddCenterSettingConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CenterSetting>(entity =>
            {
                entity.HasKey(s => s.CenterSettingId);

                entity.HasIndex(s => s.Key)
                    .IsUnique();
            });
        }

        private static void AddLeadConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lead>(entity =>
            {
                entity.HasKey(l => l.LeadId);

                entity.HasIndex(l => l.Status);
                entity.HasIndex(l => l.TelegramUserId);

                // A lead outlives the accounts it points to
                entity.HasOne(l => l.TelegramUser)
                    .WithMany()
                    .HasForeignKey(l => l.TelegramUserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(l => l.HandledBy)
                    .WithMany()
                    .HasForeignKey(l => l.HandledById)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private static void AddAttendanceConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(a => a.AttendanceId);

                // One mark per student per lesson day in a group
                entity.HasIndex(a => new { a.GroupId, a.StudentId, a.LessonDate })
                    .IsUnique();

                entity.HasIndex(a => new { a.StudentId, a.LessonDate });

                entity.HasOne(a => a.Group)
                    .WithMany()
                    .HasForeignKey(a => a.GroupId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Student)
                    .WithMany()
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.MarkedBy)
                    .WithMany()
                    .HasForeignKey(a => a.MarkedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddPaymentConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.PaymentId);

                entity.HasIndex(p => p.PeriodMonth);
                entity.HasIndex(p => p.StudentId);
                entity.HasIndex(p => p.GroupId);

                entity.Property(p => p.Amount)
                    .HasPrecision(18, 2);

                // Money records are never removed together with something else
                entity.HasOne(p => p.Student)
                    .WithMany()
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Group)
                    .WithMany()
                    .HasForeignKey(p => p.GroupId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.RecordedBy)
                    .WithMany()
                    .HasForeignKey(p => p.RecordedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddAppealConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appeal>(entity =>
            {
                entity.HasKey(a => a.AppealId);

                entity.HasIndex(a => a.Number)
                    .IsUnique();

                entity.HasIndex(a => a.Status);
                entity.HasIndex(a => a.AuthorId);
                entity.HasIndex(a => a.RecipientId);

                entity.HasOne(a => a.Author)
                    .WithMany()
                    .HasForeignKey(a => a.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Recipient)
                    .WithMany()
                    .HasForeignKey(a => a.RecipientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.HandledBy)
                    .WithMany()
                    .HasForeignKey(a => a.HandledById)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private static void AddGroupConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(g => g.GroupId);

                entity.HasIndex(g => g.TeacherId);

                entity.HasIndex(g => g.JoinCode)
                    .IsUnique();

                entity.Property(g => g.MonthlyFee)
                    .HasPrecision(18, 2);

                entity.HasOne(g => g.Teacher)
                    .WithMany()
                    .HasForeignKey(g => g.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(g => g.Students)
                    .WithOne(s => s.Group)
                    .HasForeignKey(s => s.GroupId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void AddGroupStudentConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GroupStudent>(entity =>
            {
                entity.HasKey(s => s.GroupStudentId);

                entity.HasIndex(s => new { s.GroupId, s.StudentId })
                    .IsUnique();

                entity.HasOne(s => s.Student)
                    .WithMany()
                    .HasForeignKey(s => s.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddParentStudentRelationshipConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ParentStudentRelationship>(entity =>
            {
                entity.HasKey(r => r.ParentStudentRelationshipId);

                entity.HasIndex(r => new { r.ParentId, r.StudentId })
                    .IsUnique();

                entity.HasOne(r => r.Parent)
                    .WithMany(u => u.ParentRelationships)
                    .HasForeignKey(r => r.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Student)
                    .WithMany(u => u.StudentRelationships)
                    .HasForeignKey(r => r.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.VerifiedByUser)
                    .WithMany()
                    .HasForeignKey(r => r.VerifiedBy)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private static void AddStudentPerformancePeriodConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentPerformancePeriod>(entity =>
            {
                entity.HasKey(p => p.StudentPerformancePeriodId);

                entity.HasIndex(p => p.StudentId);

                entity.Property(p => p.AverageScore).HasPrecision(5, 2);
                entity.Property(p => p.HighestScore).HasPrecision(5, 2);
                entity.Property(p => p.LowestScore).HasPrecision(5, 2);
                entity.Property(p => p.ScoreImprovement).HasPrecision(6, 2);

                entity.HasOne(p => p.Teacher)
                    .WithMany(u => u.ViewablePerformancePeriods)
                    .HasForeignKey(p => p.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Student)
                    .WithMany()
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddSubmissionAttemptConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SubmissionAttempt>(entity =>
            {
                entity.HasKey(a => a.SubmissionAttemptId);

                entity.HasIndex(a => new { a.AssignmentId, a.AttemptNumber })
                    .IsUnique();

                entity.Property(a => a.ScorePercentage).HasPrecision(5, 2);

                entity.HasOne(a => a.Assignment)
                    .WithMany(assignment => assignment.SubmissionAttempts)
                    .HasForeignKey(a => a.AssignmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Student)
                    .WithMany()
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Exam)
                    .WithMany()
                    .HasForeignKey(a => a.ExamId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddTelegramUserConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TelegramUser>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.HasIndex(u => u.TelegramId)
                    .IsUnique();

                entity.HasIndex(u => u.ParentLinkCode)
                    .IsUnique();

                entity.Property(u => u.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.LastName)
                    .HasMaxLength(100);

                entity.Property(u => u.Username)
                    .HasMaxLength(50);

                entity.Property(u => u.PhoneNumber)
                    .HasMaxLength(20);

                entity.HasMany(u => u.CreatedExams)
                    .WithOne(e => e.Teacher)
                    .HasForeignKey(e => e.CreatedByTeacherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Assignments)
                    .WithOne(a => a.Student)
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Results)
                    .WithOne(result => result.Student)
                    .HasForeignKey(result => result.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Messages)
                    .WithOne(m => m.TelegramUser)
                    .HasForeignKey(m => m.TelegramUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void AddExamConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exam>(entity =>
            {
                entity.HasKey(e => e.ExamId);

                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.CreatedByTeacherId);

                entity.HasIndex(e => e.TestKey)
                    .IsUnique();

                entity.HasOne(e => e.Group)
                    .WithMany()
                    .HasForeignKey(e => e.GroupId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.Property(e => e.ExamName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Description)
                    .HasMaxLength(1000);

                entity.Property(e => e.CorrectAnswers)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.AverageScore)
                    .HasPrecision(5, 2);

                entity.HasMany(e => e.Assignments)
                    .WithOne(a => a.Exam)
                    .HasForeignKey(a => a.ExamId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Results)
                    .WithOne(result => result.Exam)
                    .HasForeignKey(result => result.ExamId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddStudentAssignmentConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentAssignment>(entity =>
            {
                entity.HasKey(a => a.AssignmentId);

                entity.HasIndex(a => a.StudentId);
                entity.HasIndex(a => a.ExamId);
                entity.HasIndex(a => a.Status);

                entity.HasIndex(a => new { a.StudentId, a.ExamId })
                    .IsUnique();

                entity.Property(a => a.TeacherNotes)
                    .HasMaxLength(500);

                entity.HasOne(a => a.Result)
                    .WithOne(result => result.Assignment)
                    .HasForeignKey<Result>(result => result.AssignmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.AssignedByTeacher)
                    .WithMany()
                    .HasForeignKey(a => a.AssignedByTeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void AddResultConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Result>(entity =>
            {
                entity.HasKey(result => result.ResultId);

                entity.HasIndex(result => result.StudentId);
                entity.HasIndex(result => result.ExamId);
                entity.HasIndex(result => result.AssignmentId).IsUnique();
                entity.HasIndex(result => result.Status);

                entity.Property(result => result.StudentAnswers)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(result => result.ScorePercentage)
                    .HasPrecision(5, 2);

                entity.Property(result => result.Grade)
                    .HasMaxLength(5);

                entity.Property(result => result.AnswerDetails)
                    .HasMaxLength(2000);

                entity.Property(result => result.TeacherComment)
                    .HasMaxLength(1000);

                entity.HasOne(result => result.CommentedByTeacher)
                    .WithMany()
                    .HasForeignKey(result => result.CommentedByTeacherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private static void AddTelegramUserMessageConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TelegramUserMessage>(entity =>
            {
                entity.HasKey(m => m.TelegramUserMessageId);

                entity.HasIndex(m => m.TelegramUserId);
                entity.HasIndex(m => m.CreatedDate);
                entity.HasIndex(m => m.IsProcessed);

                entity.Property(m => m.MessageText)
                    .HasMaxLength(4096);

                entity.Property(m => m.ProcessingStatus)
                    .HasMaxLength(200);

                entity.Property(m => m.ErrorMessage)
                    .HasMaxLength(1000);

                entity.Property(m => m.Context)
                    .HasMaxLength(100);
            });
        }

        private static void AddNotificationConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(n => n.NotificationId);

                entity.HasIndex(n => n.RecipientId);
                entity.HasIndex(n => n.IsSent);
                entity.HasIndex(n => n.Type);

                entity.Property(n => n.Message)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(n => n.ErrorMessage)
                    .HasMaxLength(500);

                entity.HasOne(n => n.Recipient)
                    .WithMany()
                    .HasForeignKey(n => n.RecipientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void AddAdminLogConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdminLog>(entity =>
            {
                entity.HasKey(a => a.AdminLogId);

                entity.HasIndex(a => a.AdminId);
                entity.HasIndex(a => a.Action);
                entity.HasIndex(a => a.CreatedAt);

                entity.Property(a => a.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(a => a.Details)
                    .HasMaxLength(2000);

                entity.HasOne(a => a.Admin)
                    .WithMany()
                    .HasForeignKey(a => a.AdminId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}