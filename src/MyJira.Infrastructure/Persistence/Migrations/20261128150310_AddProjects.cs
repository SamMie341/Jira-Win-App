using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyJira.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261128150310_AddProjects : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ProjectId",
            table: "Issues",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Key = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Issues_ProjectId",
            table: "Issues",
            column: "ProjectId");

        migrationBuilder.AddForeignKey(
            name: "FK_Issues_Projects_ProjectId",
            table: "Issues",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Issues_Projects_ProjectId",
            table: "Issues");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropIndex(
            name: "IX_Issues_ProjectId",
            table: "Issues");

        migrationBuilder.DropColumn(
            name: "ProjectId",
            table: "Issues");
    }
}
