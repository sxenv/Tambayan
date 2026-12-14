using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261213145901_AddFriendships : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.CreateIndex(
            name: "IX_Friendships_AddresseeID",
            table: "Friendships",
            column: "AddresseeID");

        migrationBuilder.CreateIndex(
            name: "IX_Friendships_RequesterID_AddresseeID",
            table: "Friendships",
            columns: new[] { "RequesterID", "AddresseeID" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Friendships");
    }
}
