using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261205140216_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ScoutPoints = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserID);
            });

        migrationBuilder.CreateTable(
            name: "Venues",
            columns: table => new
            {
                VenueID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OwnerID = table.Column<int>(type: "int", nullable: false),
                VenueName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                OfficialStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VibeTags = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Venues", x => x.VenueID);
                table.ForeignKey(
                    name: "FK_Venues_Users_OwnerID",
                    column: x => x.OwnerID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CrowdPulses",
            columns: table => new
            {
                PulseID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueID = table.Column<int>(type: "int", nullable: false),
                UserID = table.Column<int>(type: "int", nullable: false),
                CrowdLevel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VibeNote = table.Column<string>(type: "nvarchar(240)", maxLength: 240, nullable: true),
                CheckedInAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CrowdPulses", x => x.PulseID);
                table.ForeignKey(
                    name: "FK_CrowdPulses_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CrowdPulses_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SpotLists",
            columns: table => new
            {
                ListID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: false),
                VenueID = table.Column<int>(type: "int", nullable: false),
                ListTitle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpotLists", x => x.ListID);
                table.ForeignKey(
                    name: "FK_SpotLists_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SpotLists_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VenueQuestions",
            columns: table => new
            {
                QuestionID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueID = table.Column<int>(type: "int", nullable: false),
                AskedByUserID = table.Column<int>(type: "int", nullable: false),
                QuestionText = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                AnswerText = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VenueQuestions", x => x.QuestionID);
                table.ForeignKey(
                    name: "FK_VenueQuestions_Users_AskedByUserID",
                    column: x => x.AskedByUserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_VenueQuestions_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "VenueReviews",
            columns: table => new
            {
                ReviewID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueID = table.Column<int>(type: "int", nullable: false),
                UserID = table.Column<int>(type: "int", nullable: false),
                Rating = table.Column<int>(type: "int", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VenueReviews", x => x.ReviewID);
                table.ForeignKey(
                    name: "FK_VenueReviews_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_VenueReviews_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CrowdPulses_UserID",
            table: "CrowdPulses",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_CrowdPulses_VenueID",
            table: "CrowdPulses",
            column: "VenueID");

        migrationBuilder.CreateIndex(
            name: "IX_SpotLists_UserID",
            table: "SpotLists",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_SpotLists_VenueID",
            table: "SpotLists",
            column: "VenueID");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_VenueQuestions_AskedByUserID",
            table: "VenueQuestions",
            column: "AskedByUserID");

        migrationBuilder.CreateIndex(
            name: "IX_VenueQuestions_VenueID",
            table: "VenueQuestions",
            column: "VenueID");

        migrationBuilder.CreateIndex(
            name: "IX_VenueReviews_UserID",
            table: "VenueReviews",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_VenueReviews_VenueID",
            table: "VenueReviews",
            column: "VenueID");

        migrationBuilder.CreateIndex(
            name: "IX_Venues_OwnerID",
            table: "Venues",
            column: "OwnerID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CrowdPulses");

        migrationBuilder.DropTable(
            name: "SpotLists");

        migrationBuilder.DropTable(
            name: "VenueQuestions");

        migrationBuilder.DropTable(
            name: "VenueReviews");

        migrationBuilder.DropTable(
            name: "Venues");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
