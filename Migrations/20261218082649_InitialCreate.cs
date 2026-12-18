using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261218082649_InitialCreate : Migration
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
                Country = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Bio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                OfficialStatusUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsOwnerVerified = table.Column<bool>(type: "bit", nullable: false),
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
            name: "OwnershipClaim",
            columns: table => new
            {
                ClaimID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueID = table.Column<int>(type: "int", nullable: false),
                UserID = table.Column<int>(type: "int", nullable: false),
                BusinessName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                ProofType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                ProofFileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                OriginalFileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReviewedByID = table.Column<int>(type: "int", nullable: true),
                ReviewNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OwnershipClaim", x => x.ClaimID);
                table.ForeignKey(
                    name: "FK_OwnershipClaim_Venues_VenueID",
                    column: x => x.VenueID,
                    principalTable: "Venues",
                    principalColumn: "VenueID",
                    onDelete: ReferentialAction.Cascade);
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
            name: "IX_Friendships_AddresseeID",
            table: "Friendships",
            column: "AddresseeID");

        migrationBuilder.CreateIndex(
            name: "IX_Friendships_RequesterID_AddresseeID",
            table: "Friendships",
            columns: new[] { "RequesterID", "AddresseeID" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OwnershipClaim_VenueID",
            table: "OwnershipClaim",
            column: "VenueID");

        migrationBuilder.CreateIndex(
            name: "IX_PlaceEntries_UserID_VenueID_ListType",
            table: "PlaceEntries",
            columns: new[] { "UserID", "VenueID", "ListType" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlaceEntries_VenueID",
            table: "PlaceEntries",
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
            name: "Friendships");

        migrationBuilder.DropTable(
            name: "OwnershipClaim");

        migrationBuilder.DropTable(
            name: "PlaceEntries");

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
