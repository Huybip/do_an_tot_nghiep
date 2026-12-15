using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214020939_AddPeople : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "learner");

        migrationBuilder.EnsureSchema(
            name: "lecturer");

        migrationBuilder.CreateTable(
            name: "AdministrativeClasses",
            schema: "learner",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CohortId = table.Column<int>(type: "int", nullable: false),
                MajorId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AdministrativeClasses", x => x.Id);
                table.ForeignKey(
                    name: "FK_AdministrativeClasses_Cohorts_CohortId",
                    column: x => x.CohortId,
                    principalSchema: "academic",
                    principalTable: "Cohorts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_AdministrativeClasses_Majors_MajorId",
                    column: x => x.MajorId,
                    principalSchema: "org",
                    principalTable: "Majors",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Lecturers",
            schema: "lecturer",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LecturerCode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                DepartmentId = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Lecturers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Lecturers_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalSchema: "org",
                    principalTable: "Departments",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Students",
            schema: "learner",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentCode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                CurriculumId = table.Column<int>(type: "int", nullable: false),
                ClassId = table.Column<int>(type: "int", nullable: true),
                DeliveryModeId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
                table.CheckConstraint("CK_Students_Status", "[Status] BETWEEN 1 AND 4");
                table.ForeignKey(
                    name: "FK_Students_AdministrativeClasses_ClassId",
                    column: x => x.ClassId,
                    principalSchema: "learner",
                    principalTable: "AdministrativeClasses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Students_Curriculums_CurriculumId",
                    column: x => x.CurriculumId,
                    principalSchema: "academic",
                    principalTable: "Curriculums",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Students_DeliveryModes_DeliveryModeId",
                    column: x => x.DeliveryModeId,
                    principalSchema: "academic",
                    principalTable: "DeliveryModes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "LecturerCourses",
            schema: "lecturer",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LecturerId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LecturerCourses", x => x.Id);
                table.ForeignKey(
                    name: "FK_LecturerCourses_Courses_CourseId",
                    column: x => x.CourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_LecturerCourses_Lecturers_LecturerId",
                    column: x => x.LecturerId,
                    principalSchema: "lecturer",
                    principalTable: "Lecturers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_AdministrativeClasses_Code",
            schema: "learner",
            table: "AdministrativeClasses",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_AdministrativeClasses_CohortId",
            schema: "learner",
            table: "AdministrativeClasses",
            column: "CohortId");

        migrationBuilder.CreateIndex(
            name: "IX_AdministrativeClasses_MajorId",
            schema: "learner",
            table: "AdministrativeClasses",
            column: "MajorId");

        migrationBuilder.CreateIndex(
            name: "IX_LecturerCourses_CourseId",
            schema: "lecturer",
            table: "LecturerCourses",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_LecturerCourses_LecturerId_CourseId",
            schema: "lecturer",
            table: "LecturerCourses",
            columns: new[] { "LecturerId", "CourseId" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Lecturers_DepartmentId",
            schema: "lecturer",
            table: "Lecturers",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Lecturers_LecturerCode",
            schema: "lecturer",
            table: "Lecturers",
            column: "LecturerCode",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Students_ClassId",
            schema: "learner",
            table: "Students",
            column: "ClassId");

        migrationBuilder.CreateIndex(
            name: "IX_Students_CurriculumId",
            schema: "learner",
            table: "Students",
            column: "CurriculumId");

        migrationBuilder.CreateIndex(
            name: "IX_Students_DeliveryModeId",
            schema: "learner",
            table: "Students",
            column: "DeliveryModeId");

        migrationBuilder.CreateIndex(
            name: "IX_Students_StudentCode",
            schema: "learner",
            table: "Students",
            column: "StudentCode",
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LecturerCourses",
            schema: "lecturer");

        migrationBuilder.DropTable(
            name: "Students",
            schema: "learner");

        migrationBuilder.DropTable(
            name: "Lecturers",
            schema: "lecturer");

        migrationBuilder.DropTable(
            name: "AdministrativeClasses",
            schema: "learner");
    }
}
