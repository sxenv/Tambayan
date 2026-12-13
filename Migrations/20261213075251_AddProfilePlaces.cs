using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261213075251_AddProfilePlaces : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AvatarUrl",
            table: "Users",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Bio",
            table: "Users",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Country",
            table: "Users",
            type: "nvarchar(60)",
            maxLength: 60,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "PlaceEntries",
            columns: table => new
            {
                PlaceEntryID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: false),
                VenueID = table.Column<int>(type: "int", nullable: false),
                ListType = table.Column<int>(type: "int", nullable: false),
                Rating = table.Column<int>(type: "int", nullable: true),
                Rank = table.Column<int>(type: "int", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlaceEntries", x => x.PlaceEntryID);
                table.ForeignKey(
                    name: "FK_PlaceEntries_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PlaceEntries_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PlaceEntries_UserID_VenueID_ListType",
            table: "PlaceEntries",
            columns: new[] { "UserID", "VenueID", "ListType" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlaceEntries_VenueID",
            table: "PlaceEntries",
            column: "VenueID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PlaceEntries");

        migrationBuilder.DropColumn(
            name: "AvatarUrl",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Bio",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Country",
            table: "Users");
    }
}
