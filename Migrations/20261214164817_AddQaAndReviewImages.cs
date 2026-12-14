using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tambayan.Migrations;

/// <inheritdoc />
public partial class _20261214164817_AddQaAndReviewImages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImageUrl",
            table: "VenueReviews",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AnswerImageUrl",
            table: "VenueQuestions",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "QuestionImageUrl",
            table: "VenueQuestions",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImageUrl",
            table: "VenueReviews");

        migrationBuilder.DropColumn(
            name: "AnswerImageUrl",
            table: "VenueQuestions");

        migrationBuilder.DropColumn(
            name: "QuestionImageUrl",
            table: "VenueQuestions");
    }
}
