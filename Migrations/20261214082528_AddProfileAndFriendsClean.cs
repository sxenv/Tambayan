using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261214082528_AddProfileAndFriendsClean : Migration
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
            name: "Friendships",
            columns: table => new
            {
                FriendshipID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RequesterID = table.Column<int>(type: "int", nullable: false),
                AddresseeID = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Friendships", x => x.FriendshipID);
                table.ForeignKey(
                    name: "FK_Friendships_Users_AddresseeID",
                    column: x => x.AddresseeID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Friendships_Users_RequesterID",
                    column: x => x.RequesterID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
            });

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
            name: "IX_Friendships_AddresseeID",
            table: "Friendships",
            column: "AddresseeID");

        migrationBuilder.CreateIndex(
            name: "IX_Friendships_RequesterID_AddresseeID",
            table: "Friendships",
            columns: new[] { "RequesterID", "AddresseeID" },
            unique: true);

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
            name: "Friendships");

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
