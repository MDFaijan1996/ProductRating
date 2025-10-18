using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductRating.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class changed_column_name_prd01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "prd00display_order",
                schema: "dbo",
                table: "prd00sizes");

            migrationBuilder.RenameColumn(
                name: "prd01active",
                schema: "dbo",
                table: "prd01categories",
                newName: "prd01status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "prd01status",
                schema: "dbo",
                table: "prd01categories",
                newName: "prd01active");

            migrationBuilder.AddColumn<int>(
                name: "prd00display_order",
                schema: "dbo",
                table: "prd00sizes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
