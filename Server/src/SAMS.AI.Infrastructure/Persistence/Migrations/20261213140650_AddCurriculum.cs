using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213140650_AddCurriculum : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Cohorts",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AdmissionYear = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cohorts", x => x.Id);
                table.CheckConstraint("CK_Cohorts_Year", "[AdmissionYear] BETWEEN 1990 AND 2100");
            });

        migrationBuilder.CreateTable(
            name: "Courses",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Credits = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                TheoryPeriods = table.Column<int>(type: "int", nullable: false),
                PracticePeriods = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.Id);
                table.CheckConstraint("CK_Courses_Credits", "[Credits] > 0");
            });

        migrationBuilder.CreateTable(
            name: "Curriculums",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MajorId = table.Column<int>(type: "int", nullable: false),
                CohortId = table.Column<int>(type: "int", nullable: false),
                EducationLevelId = table.Column<int>(type: "int", nullable: false),
                TrainingTypeId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false),
                RequiredCredits = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Curriculums", x => x.Id);
                table.ForeignKey(
                    name: "FK_Curriculums_Cohorts_CohortId",
                    column: x => x.CohortId,
                    principalSchema: "academic",
                    principalTable: "Cohorts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Curriculums_EducationLevels_EducationLevelId",
                    column: x => x.EducationLevelId,
                    principalSchema: "academic",
                    principalTable: "EducationLevels",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Curriculums_Majors_MajorId",
                    column: x => x.MajorId,
                    principalSchema: "org",
                    principalTable: "Majors",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Curriculums_TrainingTypes_TrainingTypeId",
                    column: x => x.TrainingTypeId,
                    principalSchema: "academic",
                    principalTable: "TrainingTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CoursePrerequisites",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseId = table.Column<int>(type: "int", nullable: false),
                RequiredCourseId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<byte>(type: "tinyint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CoursePrerequisites", x => x.Id);
                table.CheckConstraint("CK_CoursePrerequisites_Self", "[CourseId] <> [RequiredCourseId]");
                table.ForeignKey(
                    name: "FK_CoursePrerequisites_Courses_CourseId",
                    column: x => x.CourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CoursePrerequisites_Courses_RequiredCourseId",
                    column: x => x.RequiredCourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "CurriculumCourses",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CurriculumId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                IsRequired = table.Column<bool>(type: "bit", nullable: false),
                ElectiveGroup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                SuggestedTerm = table.Column<int>(type: "int", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CurriculumCourses", x => x.Id);
                table.ForeignKey(
                    name: "FK_CurriculumCourses_Courses_CourseId",
                    column: x => x.CourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CurriculumCourses_Curriculums_CurriculumId",
                    column: x => x.CurriculumId,
                    principalSchema: "academic",
                    principalTable: "Curriculums",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cohorts_Code",
            schema: "academic",
            table: "Cohorts",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_CoursePrerequisites_CourseId_RequiredCourseId_Type",
            schema: "academic",
            table: "CoursePrerequisites",
            columns: new[] { "CourseId", "RequiredCourseId", "Type" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_CoursePrerequisites_RequiredCourseId",
            schema: "academic",
            table: "CoursePrerequisites",
            column: "RequiredCourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Courses_Code",
            schema: "academic",
            table: "Courses",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_CurriculumCourses_CourseId",
            schema: "academic",
            table: "CurriculumCourses",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_CurriculumCourses_CurriculumId_CourseId",
            schema: "academic",
            table: "CurriculumCourses",
            columns: new[] { "CurriculumId", "CourseId" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Curriculums_CohortId",
            schema: "academic",
            table: "Curriculums",
            column: "CohortId");

        migrationBuilder.CreateIndex(
            name: "IX_Curriculums_EducationLevelId",
            schema: "academic",
            table: "Curriculums",
            column: "EducationLevelId");

        migrationBuilder.CreateIndex(
            name: "IX_Curriculums_MajorId_CohortId_EducationLevelId_TrainingTypeId_Version",
            schema: "academic",
            table: "Curriculums",
            columns: new[] { "MajorId", "CohortId", "EducationLevelId", "TrainingTypeId", "Version" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Curriculums_TrainingTypeId",
            schema: "academic",
            table: "Curriculums",
            column: "TrainingTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CoursePrerequisites",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "CurriculumCourses",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "Courses",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "Curriculums",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "Cohorts",
            schema: "academic");
    }
}
