using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261212091204_AddOwnershipClaims : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsOwnerVerified",
            table: "Venues",
            type: "bit",
            nullable: false,
            defaultValue: false);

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

        migrationBuilder.CreateIndex(
            name: "IX_OwnershipClaim_VenueID",
            table: "OwnershipClaim",
            column: "VenueID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OwnershipClaim");

        migrationBuilder.DropColumn(
            name: "IsOwnerVerified",
            table: "Venues");
    }
}
