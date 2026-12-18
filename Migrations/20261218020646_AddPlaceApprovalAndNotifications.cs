using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261218020646_AddPlaceApprovalAndNotifications : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ApprovalStatus",
            table: "Venues",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Approved");

        migrationBuilder.AddColumn<string>(
            name: "ReviewNote",
            table: "Venues",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReviewedAt",
            table: "Venues",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ReviewedByID",
            table: "Venues",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "SubmittedAt",
            table: "Venues",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<int>(
            name: "SubmittedByID",
            table: "Venues",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                NotificationID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Link = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.NotificationID);
                table.ForeignKey(
                    name: "FK_Notifications_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserID_IsRead",
            table: "Notifications",
            columns: new[] { "UserID", "IsRead" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropColumn(
            name: "ApprovalStatus",
            table: "Venues");

        migrationBuilder.DropColumn(
            name: "ReviewNote",
            table: "Venues");

        migrationBuilder.DropColumn(
            name: "ReviewedAt",
            table: "Venues");

        migrationBuilder.DropColumn(
            name: "ReviewedByID",
            table: "Venues");

        migrationBuilder.DropColumn(
            name: "SubmittedAt",
            table: "Venues");

        migrationBuilder.DropColumn(
            name: "SubmittedByID",
            table: "Venues");
    }
}
