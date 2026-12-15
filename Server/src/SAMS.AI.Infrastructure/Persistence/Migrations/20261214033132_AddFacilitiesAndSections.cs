using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214033132_AddFacilitiesAndSections : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "facility");

        migrationBuilder.AddColumn<int>(
            name: "RequiredRoomTypeId",
            schema: "academic",
            table: "Courses",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CourseSections",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                LecturerId = table.Column<int>(type: "int", nullable: true),
                MaxStudents = table.Column<int>(type: "int", nullable: false),
                RegisteredCount = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                CancelReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CourseSections", x => x.Id);
                table.CheckConstraint("CK_CourseSections_Size", "[MaxStudents] > 0 AND [RegisteredCount] BETWEEN 0 AND [MaxStudents]");
                table.CheckConstraint("CK_CourseSections_Status", "[Status] BETWEEN 1 AND 4");
                table.ForeignKey(
                    name: "FK_CourseSections_Courses_CourseId",
                    column: x => x.CourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CourseSections_Lecturers_LecturerId",
                    column: x => x.LecturerId,
                    principalSchema: "lecturer",
                    principalTable: "Lecturers",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_CourseSections_Semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalSchema: "academic",
                    principalTable: "Semesters",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "RoomTypes",
            schema: "facility",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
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
                table.PrimaryKey("PK_RoomTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TeachingPlans",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                CohortId = table.Column<int>(type: "int", nullable: false),
                ExpectedStudents = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TeachingPlans", x => x.Id);
                table.CheckConstraint("CK_TeachingPlans_Expected", "[ExpectedStudents] > 0");
                table.ForeignKey(
                    name: "FK_TeachingPlans_Cohorts_CohortId",
                    column: x => x.CohortId,
                    principalSchema: "academic",
                    principalTable: "Cohorts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_TeachingPlans_Courses_CourseId",
                    column: x => x.CourseId,
                    principalSchema: "academic",
                    principalTable: "Courses",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_TeachingPlans_Semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalSchema: "academic",
                    principalTable: "Semesters",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Rooms",
            schema: "facility",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Building = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                RoomTypeId = table.Column<int>(type: "int", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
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
                table.PrimaryKey("PK_Rooms", x => x.Id);
                table.CheckConstraint("CK_Rooms_Capacity", "[Capacity] > 0");
                table.CheckConstraint("CK_Rooms_Status", "[Status] BETWEEN 1 AND 3");
                table.ForeignKey(
                    name: "FK_Rooms_RoomTypes_RoomTypeId",
                    column: x => x.RoomTypeId,
                    principalSchema: "facility",
                    principalTable: "RoomTypes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "RoomEquipment",
            schema: "facility",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoomId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomEquipment", x => x.Id);
                table.CheckConstraint("CK_RoomEquipment_Quantity", "[Quantity] > 0");
                table.CheckConstraint("CK_RoomEquipment_Status", "[Status] BETWEEN 1 AND 2");
                table.ForeignKey(
                    name: "FK_RoomEquipment_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalSchema: "facility",
                    principalTable: "Rooms",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Courses_RequiredRoomTypeId",
            schema: "academic",
            table: "Courses",
            column: "RequiredRoomTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_CourseId",
            schema: "academic",
            table: "CourseSections",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_LecturerId",
            schema: "academic",
            table: "CourseSections",
            column: "LecturerId");

        migrationBuilder.CreateIndex(
            name: "IX_CourseSections_SemesterId_Code",
            schema: "academic",
            table: "CourseSections",
            columns: new[] { "SemesterId", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_RoomEquipment_RoomId_Name",
            schema: "facility",
            table: "RoomEquipment",
            columns: new[] { "RoomId", "Name" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_Code",
            schema: "facility",
            table: "Rooms",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_RoomTypeId",
            schema: "facility",
            table: "Rooms",
            column: "RoomTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_RoomTypes_Code",
            schema: "facility",
            table: "RoomTypes",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_TeachingPlans_CohortId",
            schema: "academic",
            table: "TeachingPlans",
            column: "CohortId");

        migrationBuilder.CreateIndex(
            name: "IX_TeachingPlans_CourseId",
            schema: "academic",
            table: "TeachingPlans",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_TeachingPlans_SemesterId_CourseId_CohortId",
            schema: "academic",
            table: "TeachingPlans",
            columns: new[] { "SemesterId", "CourseId", "CohortId" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.AddForeignKey(
            name: "FK_Courses_RoomTypes_RequiredRoomTypeId",
            schema: "academic",
            table: "Courses",
            column: "RequiredRoomTypeId",
            principalSchema: "facility",
            principalTable: "RoomTypes",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Courses_RoomTypes_RequiredRoomTypeId",
            schema: "academic",
            table: "Courses");

        migrationBuilder.DropTable(
            name: "CourseSections",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "RoomEquipment",
            schema: "facility");

        migrationBuilder.DropTable(
            name: "TeachingPlans",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "Rooms",
            schema: "facility");

        migrationBuilder.DropTable(
            name: "RoomTypes",
            schema: "facility");

        migrationBuilder.DropIndex(
            name: "IX_Courses_RequiredRoomTypeId",
            schema: "academic",
            table: "Courses");

        migrationBuilder.DropColumn(
            name: "RequiredRoomTypeId",
            schema: "academic",
            table: "Courses");
    }
}
