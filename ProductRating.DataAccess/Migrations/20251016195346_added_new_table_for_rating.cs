using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductRating.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class added_new_table_for_rating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rat01rating_reviews",
                schema: "dbo",
                columns: table => new
                {
                    rat01uin = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rat01rating = table.Column<int>(type: "int", nullable: false),
                    rat01message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rat01updated_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rat01rating_reviews", x => x.rat01uin);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rat01rating_reviews",
                schema: "dbo");
        }
    }
}
