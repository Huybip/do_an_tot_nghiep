using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212091402_AddCatalogs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "academic");

        migrationBuilder.AlterColumn<DateTime>(
            name: "RevokedAt",
            schema: "auth",
            table: "RefreshTokens",
            type: "datetime2(0)",
            precision: 0,
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true);

        migrationBuilder.AlterColumn<DateTime>(
            name: "ExpiresAt",
            schema: "auth",
            table: "RefreshTokens",
            type: "datetime2(0)",
            precision: 0,
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2");

        migrationBuilder.CreateTable(
            name: "DeliveryModes",
            schema: "academic",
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
                table.PrimaryKey("PK_DeliveryModes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EducationLevels",
            schema: "academic",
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
                table.PrimaryKey("PK_EducationLevels", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Majors",
            schema: "org",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DepartmentId = table.Column<int>(type: "int", nullable: false),
                ParentMajorId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_Majors", x => x.Id);
                table.ForeignKey(
                    name: "FK_Majors_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalSchema: "org",
                    principalTable: "Departments",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Majors_Majors_ParentMajorId",
                    column: x => x.ParentMajorId,
                    principalSchema: "org",
                    principalTable: "Majors",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Semesters",
            schema: "academic",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AcademicYear = table.Column<string>(type: "varchar(9)", unicode: false, maxLength: 9, nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false),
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
                table.PrimaryKey("PK_Semesters", x => x.Id);
                table.CheckConstraint("CK_Semesters_Dates", "[StartDate] < [EndDate]");
            });

        migrationBuilder.CreateTable(
            name: "TrainingTypes",
            schema: "academic",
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
                table.PrimaryKey("PK_TrainingTypes", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DeliveryModes_Code",
            schema: "academic",
            table: "DeliveryModes",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_EducationLevels_Code",
            schema: "academic",
            table: "EducationLevels",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Majors_Code",
            schema: "org",
            table: "Majors",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Majors_DepartmentId",
            schema: "org",
            table: "Majors",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "IX_Majors_ParentMajorId",
            schema: "org",
            table: "Majors",
            column: "ParentMajorId");

        migrationBuilder.CreateIndex(
            name: "IX_Semesters_Code",
            schema: "academic",
            table: "Semesters",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_TrainingTypes_Code",
            schema: "academic",
            table: "TrainingTypes",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DeliveryModes",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "EducationLevels",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "Majors",
            schema: "org");

        migrationBuilder.DropTable(
            name: "Semesters",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "TrainingTypes",
            schema: "academic");

        migrationBuilder.AlterColumn<DateTime>(
            name: "RevokedAt",
            schema: "auth",
            table: "RefreshTokens",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2(0)",
            oldPrecision: 0,
            oldNullable: true);

        migrationBuilder.AlterColumn<DateTime>(
            name: "ExpiresAt",
            schema: "auth",
            table: "RefreshTokens",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2(0)",
            oldPrecision: 0);
    }
}
