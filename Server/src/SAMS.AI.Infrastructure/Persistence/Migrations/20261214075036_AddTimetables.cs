using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214075036_AddTimetables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "audit");

        migrationBuilder.EnsureSchema(
            name: "timetable");

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            schema: "audit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Action = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                EntityName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                EntityId = table.Column<int>(type: "int", nullable: false),
                Detail = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Periods",
            schema: "timetable",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PeriodNo = table.Column<int>(type: "int", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: false),
                EndTime = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Periods", x => x.Id);
                table.CheckConstraint("CK_Periods_Time", "[StartTime] < [EndTime]");
            });

        migrationBuilder.CreateTable(
            name: "Timetables",
            schema: "timetable",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<byte>(type: "tinyint", nullable: false),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ApprovedBy = table.Column<int>(type: "int", nullable: true),
                ApprovedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                PublishedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Timetables", x => x.Id);
                table.CheckConstraint("CK_Timetables_Status", "[Status] BETWEEN 1 AND 4");
                table.ForeignKey(
                    name: "FK_Timetables_Semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalSchema: "academic",
                    principalTable: "Semesters",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "TimetableEntries",
            schema: "timetable",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TimetableId = table.Column<int>(type: "int", nullable: false),
                CourseSectionId = table.Column<int>(type: "int", nullable: false),
                RoomId = table.Column<int>(type: "int", nullable: false),
                DayOfWeek = table.Column<int>(type: "int", nullable: false),
                StartPeriod = table.Column<int>(type: "int", nullable: false),
                PeriodCount = table.Column<int>(type: "int", nullable: false),
                StartWeek = table.Column<int>(type: "int", nullable: false),
                EndWeek = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                UpdatedBy = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TimetableEntries", x => x.Id);
                table.CheckConstraint("CK_TimetableEntries_Day", "[DayOfWeek] BETWEEN 1 AND 7");
                table.CheckConstraint("CK_TimetableEntries_Periods", "[StartPeriod] >= 1 AND [PeriodCount] >= 1");
                table.CheckConstraint("CK_TimetableEntries_Weeks", "[StartWeek] >= 1 AND [EndWeek] >= [StartWeek]");
                table.ForeignKey(
                    name: "FK_TimetableEntries_CourseSections_CourseSectionId",
                    column: x => x.CourseSectionId,
                    principalSchema: "academic",
                    principalTable: "CourseSections",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_TimetableEntries_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalSchema: "facility",
                    principalTable: "Rooms",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_TimetableEntries_Timetables_TimetableId",
                    column: x => x.TimetableId,
                    principalSchema: "timetable",
                    principalTable: "Timetables",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_EntityName_EntityId",
            schema: "audit",
            table: "AuditLogs",
            columns: new[] { "EntityName", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_Periods_PeriodNo",
            schema: "timetable",
            table: "Periods",
            column: "PeriodNo",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_TimetableEntries_CourseSectionId",
            schema: "timetable",
            table: "TimetableEntries",
            column: "CourseSectionId");

        migrationBuilder.CreateIndex(
            name: "IX_TimetableEntries_RoomId_DayOfWeek",
            schema: "timetable",
            table: "TimetableEntries",
            columns: new[] { "RoomId", "DayOfWeek" });

        migrationBuilder.CreateIndex(
            name: "IX_TimetableEntries_TimetableId",
            schema: "timetable",
            table: "TimetableEntries",
            column: "TimetableId");

        migrationBuilder.CreateIndex(
            name: "IX_Timetables_SemesterId_Version",
            schema: "timetable",
            table: "Timetables",
            columns: new[] { "SemesterId", "Version" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "UQ_Timetables_PublishedPerSemester",
            schema: "timetable",
            table: "Timetables",
            column: "SemesterId",
            unique: true,
            filter: "[Status] = 3 AND [IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuditLogs",
            schema: "audit");

        migrationBuilder.DropTable(
            name: "Periods",
            schema: "timetable");

        migrationBuilder.DropTable(
            name: "TimetableEntries",
            schema: "timetable");

        migrationBuilder.DropTable(
            name: "Timetables",
            schema: "timetable");
    }
}
