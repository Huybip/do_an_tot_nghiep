using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261215040022_AddCourseRegistration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "registration");

        migrationBuilder.EnsureSchema(
            name: "grade");

        migrationBuilder.AddColumn<int>(
            name: "UserId",
            schema: "learner",
            table: "Students",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "RegistrationPeriods",
            schema: "registration",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                OpenAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CloseAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                MinCredits = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: true),
                MaxCredits = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: true),
                TrainingTypeId = table.Column<int>(type: "int", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RegistrationPeriods", x => x.Id);
                table.CheckConstraint("CK_RegistrationPeriods_Credits", "([MinCredits] IS NULL OR [MinCredits] >= 0) AND ([MaxCredits] IS NULL OR [MaxCredits] > 0) AND ([MinCredits] IS NULL OR [MaxCredits] IS NULL OR [MinCredits] <= [MaxCredits])");
                table.CheckConstraint("CK_RegistrationPeriods_Dates", "[OpenAt] < [CloseAt]");
                table.ForeignKey(
                    name: "FK_RegistrationPeriods_Semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalSchema: "academic",
                    principalTable: "Semesters",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_RegistrationPeriods_TrainingTypes_TrainingTypeId",
                    column: x => x.TrainingTypeId,
                    principalSchema: "academic",
                    principalTable: "TrainingTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CourseRegistrations",
            schema: "registration",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseSectionId = table.Column<int>(type: "int", nullable: false),
                RegistrationPeriodId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                RegisteredAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CourseRegistrations", x => x.Id);
                table.CheckConstraint("CK_CourseRegistrations_Status", "[Status] BETWEEN 1 AND 2");
                table.ForeignKey(
                    name: "FK_CourseRegistrations_CourseSections_CourseSectionId",
                    column: x => x.CourseSectionId,
                    principalSchema: "academic",
                    principalTable: "CourseSections",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CourseRegistrations_RegistrationPeriods_RegistrationPeriodId",
                    column: x => x.RegistrationPeriodId,
                    principalSchema: "registration",
                    principalTable: "RegistrationPeriods",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CourseRegistrations_Students_StudentId",
                    column: x => x.StudentId,
                    principalSchema: "learner",
                    principalTable: "Students",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CourseResults",
            schema: "grade",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseRegistrationId = table.Column<int>(type: "int", nullable: false),
                TotalScore = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: true),
                IsPassed = table.Column<bool>(type: "bit", nullable: false),
                PublishedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CourseResults", x => x.Id);
                table.CheckConstraint("CK_CourseResults_Score", "[TotalScore] IS NULL OR ([TotalScore] BETWEEN 0 AND 10)");
                table.ForeignKey(
                    name: "FK_CourseResults_CourseRegistrations_CourseRegistrationId",
                    column: x => x.CourseRegistrationId,
                    principalSchema: "registration",
                    principalTable: "CourseRegistrations",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Students_UserId",
            schema: "learner",
            table: "Students",
            column: "UserId",
            unique: true,
            filter: "[IsDeleted] = 0 AND [UserId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_CourseRegistrations_CourseSectionId",
            schema: "registration",
            table: "CourseRegistrations",
            column: "CourseSectionId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseRegistrations_RegistrationPeriodId",
            schema: "registration",
            table: "CourseRegistrations",
            column: "RegistrationPeriodId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseRegistrations_StudentId_RegistrationPeriodId",
            schema: "registration",
            table: "CourseRegistrations",
            columns: new[] { "StudentId", "RegistrationPeriodId" });

        migrationBuilder.CreateIndex(
            name: "UQ_CourseRegistrations_StudentSectionActive",
            schema: "registration",
            table: "CourseRegistrations",
            columns: new[] { "StudentId", "CourseSectionId" },
            unique: true,
            filter: "[Status] = 1 AND [IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_CourseResults_CourseRegistrationId",
            schema: "grade",
            table: "CourseResults",
            column: "CourseRegistrationId",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_RegistrationPeriods_SemesterId_TrainingTypeId",
            schema: "registration",
            table: "RegistrationPeriods",
            columns: new[] { "SemesterId", "TrainingTypeId" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_RegistrationPeriods_TrainingTypeId",
            schema: "registration",
            table: "RegistrationPeriods",
            column: "TrainingTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Students_Users_UserId",
            schema: "learner",
            table: "Students",
            column: "UserId",
            principalSchema: "auth",
            principalTable: "Users",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Students_Users_UserId",
            schema: "learner",
            table: "Students");

        migrationBuilder.DropTable(
            name: "CourseResults",
            schema: "grade");

        migrationBuilder.DropTable(
            name: "CourseRegistrations",
            schema: "registration");

        migrationBuilder.DropTable(
            name: "RegistrationPeriods",
            schema: "registration");

        migrationBuilder.DropIndex(
            name: "IX_Students_UserId",
            schema: "learner",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "UserId",
            schema: "learner",
            table: "Students");
    }
}
