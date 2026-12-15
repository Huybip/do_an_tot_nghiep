using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMS.AI.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212170221_AddUserEmail : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Email",
            schema: "auth",
            table: "Users",
            type: "nvarchar(254)",
            maxLength: 254,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            schema: "auth",
            table: "Users",
            column: "Email",
            unique: true,
            filter: "[IsDeleted] = 0 AND [Email] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_Email",
            schema: "auth",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Email",
            schema: "auth",
            table: "Users");
    }
}
