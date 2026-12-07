using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mauren.DynamicDns.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261206231306_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DnsEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                DomainName = table.Column<string>(type: "TEXT", maxLength: 253, nullable: false),
                ProviderType = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                ProviderCredential = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DnsEntries", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DnsEntries");
    }
}
