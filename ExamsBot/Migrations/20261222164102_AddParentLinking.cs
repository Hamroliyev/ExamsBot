using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamsBot.Migrations
{
    /// <inheritdoc />
    public partial class AddParentLinking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_ParentId",
                table: "ParentStudentRelationship");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_StudentId",
                table: "ParentStudentRelationship");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_VerifiedBy",
                table: "ParentStudentRelationship");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentStudentRelationship",
                table: "ParentStudentRelationship");

            migrationBuilder.RenameTable(
                name: "ParentStudentRelationship",
                newName: "ParentStudentRelationships");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationship_VerifiedBy",
                table: "ParentStudentRelationships",
                newName: "IX_ParentStudentRelationships_VerifiedBy");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationship_StudentId",
                table: "ParentStudentRelationships",
                newName: "IX_ParentStudentRelationships_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationship_ParentId_StudentId",
                table: "ParentStudentRelationships",
                newName: "IX_ParentStudentRelationships_ParentId_StudentId");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastWeeklyReportAt",
                table: "TelegramUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentLinkCode",
                table: "TelegramUsers",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentStudentRelationships",
                table: "ParentStudentRelationships",
                column: "ParentStudentRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramUsers_ParentLinkCode",
                table: "TelegramUsers",
                column: "ParentLinkCode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_ParentId",
                table: "ParentStudentRelationships",
                column: "ParentId",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_StudentId",
                table: "ParentStudentRelationships",
                column: "StudentId",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_VerifiedBy",
                table: "ParentStudentRelationships",
                column: "VerifiedBy",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_ParentId",
                table: "ParentStudentRelationships");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_StudentId",
                table: "ParentStudentRelationships");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentStudentRelationships_TelegramUsers_VerifiedBy",
                table: "ParentStudentRelationships");

            migrationBuilder.DropIndex(
                name: "IX_TelegramUsers_ParentLinkCode",
                table: "TelegramUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentStudentRelationships",
                table: "ParentStudentRelationships");

            migrationBuilder.DropColumn(
                name: "LastWeeklyReportAt",
                table: "TelegramUsers");

            migrationBuilder.DropColumn(
                name: "ParentLinkCode",
                table: "TelegramUsers");

            migrationBuilder.RenameTable(
                name: "ParentStudentRelationships",
                newName: "ParentStudentRelationship");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationships_VerifiedBy",
                table: "ParentStudentRelationship",
                newName: "IX_ParentStudentRelationship_VerifiedBy");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationships_StudentId",
                table: "ParentStudentRelationship",
                newName: "IX_ParentStudentRelationship_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentStudentRelationships_ParentId_StudentId",
                table: "ParentStudentRelationship",
                newName: "IX_ParentStudentRelationship_ParentId_StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentStudentRelationship",
                table: "ParentStudentRelationship",
                column: "ParentStudentRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_ParentId",
                table: "ParentStudentRelationship",
                column: "ParentId",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_StudentId",
                table: "ParentStudentRelationship",
                column: "StudentId",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentStudentRelationship_TelegramUsers_VerifiedBy",
                table: "ParentStudentRelationship",
                column: "VerifiedBy",
                principalTable: "TelegramUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
