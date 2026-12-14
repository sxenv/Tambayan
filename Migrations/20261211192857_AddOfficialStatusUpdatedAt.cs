using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261211192857_AddOfficialStatusUpdatedAt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "OfficialStatusUpdatedAt",
            table: "Venues",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "OfficialStatusUpdatedAt",
            table: "Venues");
    }
}
