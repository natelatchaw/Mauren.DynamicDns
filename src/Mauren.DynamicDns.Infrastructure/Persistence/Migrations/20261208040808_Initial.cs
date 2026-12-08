using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mauren.DynamicDns.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261208040808_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProviderAccounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 253, nullable: false),
                ProviderType = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                EncryptedCredential = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProviderAccounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Domains",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 253, nullable: false),
                ZoneId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                AccountId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Domains", x => x.Id);
                table.ForeignKey(
                    name: "FK_Domains_ProviderAccounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "ProviderAccounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Domains_AccountId",
            table: "Domains",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_Domains_Name",
            table: "Domains",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProviderAccounts_Name",
            table: "ProviderAccounts",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Domains");

        migrationBuilder.DropTable(
            name: "ProviderAccounts");
    }
}
