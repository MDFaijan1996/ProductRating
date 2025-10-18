using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductRating.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class added_new_column_for_rating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_rat01rating_reviews_rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews",
                column: "rat01prd02uin");

            migrationBuilder.AddForeignKey(
                name: "FK_rat01rating_reviews_prd02products_rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews",
                column: "rat01prd02uin",
                principalSchema: "dbo",
                principalTable: "prd02products",
                principalColumn: "prd02uin",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rat01rating_reviews_prd02products_rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews");

            migrationBuilder.DropIndex(
                name: "IX_rat01rating_reviews_rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews");

            migrationBuilder.DropColumn(
                name: "rat01prd02uin",
                schema: "dbo",
                table: "rat01rating_reviews");
        }
    }
}
