using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductRating.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class added_username_in_rating_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserName",
                schema: "dbo",
                table: "rat01rating_reviews",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                schema: "dbo",
                table: "rat01rating_reviews");
        }
    }
}
