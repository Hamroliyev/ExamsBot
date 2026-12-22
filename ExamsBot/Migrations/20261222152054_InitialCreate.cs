using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamsBot.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TelegramUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    IsFullyRegistered = table.Column<bool>(type: "INTEGER", nullable: false),
                    CurrentRegistrationStep = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastActive = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdminLog",
                columns: table => new
                {
                    AdminLogId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AdminId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Action = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    AffectedUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    AffectedExamId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Details = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminLog", x => x.AdminLogId);
                    table.ForeignKey(
                        name: "FK_AdminLog_TelegramUsers_AdminId",
                        column: x => x.AdminId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Exams",
                columns: table => new
                {
                    ExamId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExamName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    QuestionCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectAnswers = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    TestKey = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    KeyGeneratedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsKeyActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    Deadline = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedByTeacherId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TotalAssignments = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    AverageScore = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    MaxAttemptsAllowed = table.Column<int>(type: "INTEGER", nullable: false),
                    StudentsNotified = table.Column<bool>(type: "INTEGER", nullable: false),
                    StudentsNotifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exams", x => x.ExamId);
                    table.ForeignKey(
                        name: "FK_Exams_TelegramUsers_CreatedByTeacherId",
                        column: x => x.CreatedByTeacherId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RecipientId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    IsSent = table.Column<bool>(type: "INTEGER", nullable: false),
                    SentAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDelivered = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RetryCount = table.Column<int>(type: "INTEGER", nullable: false),
                    ErrorMessage = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    RelatedExamId = table.Column<Guid>(type: "TEXT", nullable: true),
                    RelatedAssignmentId = table.Column<Guid>(type: "TEXT", nullable: true),
                    RelatedResultId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_TelegramUsers_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParentStudentRelationship",
                columns: table => new
                {
                    ParentStudentRelationshipId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ParentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RelationshipType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IsVerified = table.Column<bool>(type: "INTEGER", nullable: false),
                    VerifiedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentStudentRelationship", x => x.ParentStudentRelationshipId);
                    table.ForeignKey(
                        name: "FK_ParentStudentRelationship_TelegramUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentStudentRelationship_TelegramUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentStudentRelationship_TelegramUsers_VerifiedBy",
                        column: x => x.VerifiedBy,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "StudentPerformancePeriod",
                columns: table => new
                {
                    StudentPerformancePeriodId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TeacherId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PeriodType = table.Column<int>(type: "INTEGER", nullable: false),
                    PeriodStartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PeriodEndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalExamsTaken = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalExamsPassed = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalExamsFailed = table.Column<int>(type: "INTEGER", nullable: false),
                    AverageScore = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    HighestScore = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    LowestScore = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    TotalAttempts = table.Column<int>(type: "INTEGER", nullable: false),
                    ScoreImprovement = table.Column<decimal>(type: "TEXT", precision: 6, scale: 2, nullable: false),
                    CalculatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentPerformancePeriod", x => x.StudentPerformancePeriodId);
                    table.ForeignKey(
                        name: "FK_StudentPerformancePeriod_TelegramUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentPerformancePeriod_TelegramUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TelegramUserMessage",
                columns: table => new
                {
                    TelegramUserMessageId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TelegramUserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    MessageId = table.Column<long>(type: "INTEGER", nullable: false),
                    ChatId = table.Column<long>(type: "INTEGER", nullable: false),
                    MessageText = table.Column<string>(type: "TEXT", maxLength: 4096, nullable: true),
                    MessageType = table.Column<int>(type: "INTEGER", nullable: false),
                    Direction = table.Column<int>(type: "INTEGER", nullable: false),
                    IsProcessed = table.Column<bool>(type: "INTEGER", nullable: false),
                    ProcessingStatus = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ErrorMessage = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    RetryCount = table.Column<int>(type: "INTEGER", nullable: false),
                    Context = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RelatedExamId = table.Column<Guid>(type: "TEXT", nullable: true),
                    RelatedAssignmentId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramUserMessage", x => x.TelegramUserMessageId);
                    table.ForeignKey(
                        name: "FK_TelegramUserMessage_TelegramUsers_TelegramUserId",
                        column: x => x.TelegramUserId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentAssignments",
                columns: table => new
                {
                    AssignmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExamId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignedByTeacherId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    TestKey = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    AttemptsUsed = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxAttemptsAllowed = table.Column<int>(type: "INTEGER", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CustomDeadline = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TeacherNotes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    NotificationSent = table.Column<bool>(type: "INTEGER", nullable: false),
                    NotificationSentAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAssignments", x => x.AssignmentId);
                    table.ForeignKey(
                        name: "FK_StudentAssignments_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAssignments_TelegramUsers_AssignedByTeacherId",
                        column: x => x.AssignedByTeacherId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAssignments_TelegramUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Results",
                columns: table => new
                {
                    ResultId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExamId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentAnswers = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    AttemptsCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectCount = table.Column<int>(type: "INTEGER", nullable: false),
                    WrongCount = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalQuestions = table.Column<int>(type: "INTEGER", nullable: false),
                    ScorePercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    BestAttemptScore = table.Column<decimal>(type: "TEXT", nullable: false),
                    AverageAttemptScore = table.Column<decimal>(type: "TEXT", nullable: false),
                    Grade = table.Column<string>(type: "TEXT", maxLength: 5, nullable: true),
                    IsPassed = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FirstAttemptAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastAttemptAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TimeTaken = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                    IsLateSubmission = table.Column<bool>(type: "INTEGER", nullable: false),
                    AnswerDetails = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    TeacherComment = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CommentedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CommentedByTeacherId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Results", x => x.ResultId);
                    table.ForeignKey(
                        name: "FK_Results_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Results_StudentAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "StudentAssignments",
                        principalColumn: "AssignmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Results_TelegramUsers_CommentedByTeacherId",
                        column: x => x.CommentedByTeacherId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Results_TelegramUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubmissionAttempt",
                columns: table => new
                {
                    SubmissionAttemptId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StudentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExamId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AttemptNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    StudentAnswers = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    TestKeyUsed = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CorrectCount = table.Column<int>(type: "INTEGER", nullable: false),
                    WrongCount = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalQuestions = table.Column<int>(type: "INTEGER", nullable: false),
                    ScorePercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    Grade = table.Column<string>(type: "TEXT", maxLength: 5, nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TimeTaken = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                    IsLateSubmission = table.Column<bool>(type: "INTEGER", nullable: false),
                    AnswerDetails = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IsBestAttempt = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ResultId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubmissionAttempt", x => x.SubmissionAttemptId);
                    table.ForeignKey(
                        name: "FK_SubmissionAttempt_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "ExamId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubmissionAttempt_Results_ResultId",
                        column: x => x.ResultId,
                        principalTable: "Results",
                        principalColumn: "ResultId");
                    table.ForeignKey(
                        name: "FK_SubmissionAttempt_StudentAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "StudentAssignments",
                        principalColumn: "AssignmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubmissionAttempt_TelegramUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminLog_Action",
                table: "AdminLog",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AdminLog_AdminId",
                table: "AdminLog",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminLog_CreatedAt",
                table: "AdminLog",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_CreatedByTeacherId",
                table: "Exams",
                column: "CreatedByTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_Status",
                table: "Exams",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_IsSent",
                table: "Notifications",
                column: "IsSent");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RecipientId",
                table: "Notifications",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_Type",
                table: "Notifications",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_ParentStudentRelationship_ParentId_StudentId",
                table: "ParentStudentRelationship",
                columns: new[] { "ParentId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParentStudentRelationship_StudentId",
                table: "ParentStudentRelationship",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentStudentRelationship_VerifiedBy",
                table: "ParentStudentRelationship",
                column: "VerifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Results_AssignmentId",
                table: "Results",
                column: "AssignmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Results_CommentedByTeacherId",
                table: "Results",
                column: "CommentedByTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Results_ExamId",
                table: "Results",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_Results_Status",
                table: "Results",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Results_StudentId",
                table: "Results",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssignments_AssignedByTeacherId",
                table: "StudentAssignments",
                column: "AssignedByTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssignments_ExamId",
                table: "StudentAssignments",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssignments_Status",
                table: "StudentAssignments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssignments_StudentId",
                table: "StudentAssignments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssignments_StudentId_ExamId",
                table: "StudentAssignments",
                columns: new[] { "StudentId", "ExamId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentPerformancePeriod_StudentId",
                table: "StudentPerformancePeriod",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPerformancePeriod_TeacherId",
                table: "StudentPerformancePeriod",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionAttempt_AssignmentId_AttemptNumber",
                table: "SubmissionAttempt",
                columns: new[] { "AssignmentId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionAttempt_ExamId",
                table: "SubmissionAttempt",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionAttempt_ResultId",
                table: "SubmissionAttempt",
                column: "ResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionAttempt_StudentId",
                table: "SubmissionAttempt",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramUserMessage_CreatedDate",
                table: "TelegramUserMessage",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramUserMessage_IsProcessed",
                table: "TelegramUserMessage",
                column: "IsProcessed");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramUserMessage_TelegramUserId",
                table: "TelegramUserMessage",
                column: "TelegramUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramUsers_TelegramId",
                table: "TelegramUsers",
                column: "TelegramId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminLog");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "ParentStudentRelationship");

            migrationBuilder.DropTable(
                name: "StudentPerformancePeriod");

            migrationBuilder.DropTable(
                name: "SubmissionAttempt");

            migrationBuilder.DropTable(
                name: "TelegramUserMessage");

            migrationBuilder.DropTable(
                name: "Results");

            migrationBuilder.DropTable(
                name: "StudentAssignments");

            migrationBuilder.DropTable(
                name: "Exams");

            migrationBuilder.DropTable(
                name: "TelegramUsers");
        }
    }
}
