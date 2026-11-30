using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyJira.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261130042609_AddUsersAndAuth : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AssigneeId",
            table: "Issues",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "AuthorId",
            table: "Comments",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AuthorName",
            table: "Comments",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Username = table.Column<string>(type: "text", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Issues_AssigneeId",
            table: "Issues",
            column: "AssigneeId");

        migrationBuilder.CreateIndex(
            name: "IX_Comments_AuthorId",
            table: "Comments",
            column: "AuthorId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Comments_Users_AuthorId",
            table: "Comments",
            column: "AuthorId",
            principalTable: "Users",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Issues_Users_AssigneeId",
            table: "Issues",
            column: "AssigneeId",
            principalTable: "Users",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Comments_Users_AuthorId",
            table: "Comments");

        migrationBuilder.DropForeignKey(
            name: "FK_Issues_Users_AssigneeId",
            table: "Issues");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Issues_AssigneeId",
            table: "Issues");

        migrationBuilder.DropIndex(
            name: "IX_Comments_AuthorId",
            table: "Comments");

        migrationBuilder.DropColumn(
            name: "AssigneeId",
            table: "Issues");

        migrationBuilder.DropColumn(
            name: "AuthorId",
            table: "Comments");

        migrationBuilder.DropColumn(
            name: "AuthorName",
            table: "Comments");
    }
}
