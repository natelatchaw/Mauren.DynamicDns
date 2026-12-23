using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mauren.DynamicDns.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223213404_AddSchedules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Schedules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                DomainId = table.Column<Guid>(type: "TEXT", nullable: false),
                CronExpression = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedules", x => x.Id);
                table.ForeignKey(
                    name: "FK_Schedules_Domains_DomainId",
                    column: x => x.DomainId,
                    principalTable: "Domains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Schedules_DomainId_CronExpression",
            table: "Schedules",
            columns: new[] { "DomainId", "CronExpression" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Schedules");
    }
}
