using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductRating.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class added_new_table_for_product_details : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "prd00sizes",
                schema: "dbo",
                columns: table => new
                {
                    prd00uin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prd00size_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd00created_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd00created_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd00updated_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd00updated_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd00display_order = table.Column<int>(type: "int", nullable: false),
                    prd00status = table.Column<bool>(type: "bit", nullable: false),
                    prd00deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prd00sizes", x => x.prd00uin);
                });

            migrationBuilder.CreateTable(
                name: "prd01categories",
                schema: "dbo",
                columns: table => new
                {
                    prd01uin = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prd01name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd01display_order = table.Column<int>(type: "int", nullable: false),
                    prd01active = table.Column<bool>(type: "bit", nullable: false),
                    prd01deleted = table.Column<bool>(type: "bit", nullable: false),
                    prd01created_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd01created_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd01updated_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd01updated_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd01description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prd01categories", x => x.prd01uin);
                });

            migrationBuilder.CreateTable(
                name: "prd02products",
                schema: "dbo",
                columns: table => new
                {
                    prd02uin = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prd02prd01uin = table.Column<long>(type: "bigint", nullable: false),
                    prd02name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd02quantity = table.Column<long>(type: "bigint", nullable: false),
                    prd02description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prd02price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    prd02display_order = table.Column<int>(type: "int", nullable: false),
                    prd02has_size = table.Column<bool>(type: "bit", nullable: false),
                    prd02status = table.Column<bool>(type: "bit", nullable: false),
                    prd02deleted = table.Column<bool>(type: "bit", nullable: false),
                    prd02created_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd02created_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    prd02updated_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    prd02updated_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prd02products", x => x.prd02uin);
                    table.ForeignKey(
                        name: "FK_prd02products_prd01categories_prd02prd01uin",
                        column: x => x.prd02prd01uin,
                        principalSchema: "dbo",
                        principalTable: "prd01categories",
                        principalColumn: "prd01uin",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prd03product_sizes",
                schema: "dbo",
                columns: table => new
                {
                    prd03uin = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prd03prd02uin = table.Column<long>(type: "bigint", nullable: false),
                    prd03prd00uin = table.Column<int>(type: "int", nullable: false),
                    prd03price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    prd03quantity = table.Column<int>(type: "int", nullable: false),
                    prd03display_order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prd03product_sizes", x => x.prd03uin);
                    table.ForeignKey(
                        name: "FK_prd03product_sizes_prd00sizes_prd03prd00uin",
                        column: x => x.prd03prd00uin,
                        principalSchema: "dbo",
                        principalTable: "prd00sizes",
                        principalColumn: "prd00uin",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prd03product_sizes_prd02products_prd03prd02uin",
                        column: x => x.prd03prd02uin,
                        principalSchema: "dbo",
                        principalTable: "prd02products",
                        principalColumn: "prd02uin",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prd04product_images",
                schema: "dbo",
                columns: table => new
                {
                    prd04uin = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prd04prd02uin = table.Column<long>(type: "bigint", nullable: false),
                    prd04image_path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    prd04image_name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prd04product_images", x => x.prd04uin);
                    table.ForeignKey(
                        name: "FK_prd04product_images_prd02products_prd04prd02uin",
                        column: x => x.prd04prd02uin,
                        principalSchema: "dbo",
                        principalTable: "prd02products",
                        principalColumn: "prd02uin",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_prd00size_name",
                schema: "dbo",
                table: "prd00sizes",
                column: "prd00size_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prd01category_name",
                schema: "dbo",
                table: "prd01categories",
                column: "prd01name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prd02product_name",
                schema: "dbo",
                table: "prd02products",
                column: "prd02name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_prd02products_prd02prd01uin",
                schema: "dbo",
                table: "prd02products",
                column: "prd02prd01uin");

            migrationBuilder.CreateIndex(
                name: "IX_prd03product_sizes_prd03prd00uin",
                schema: "dbo",
                table: "prd03product_sizes",
                column: "prd03prd00uin");

            migrationBuilder.CreateIndex(
                name: "IX_prd03product_sizes_prd03prd02uin",
                schema: "dbo",
                table: "prd03product_sizes",
                column: "prd03prd02uin");

            migrationBuilder.CreateIndex(
                name: "IX_prd04product_images_prd04prd02uin",
                schema: "dbo",
                table: "prd04product_images",
                column: "prd04prd02uin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prd03product_sizes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "prd04product_images",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "prd00sizes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "prd02products",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "prd01categories",
                schema: "dbo");
        }
    }
}
