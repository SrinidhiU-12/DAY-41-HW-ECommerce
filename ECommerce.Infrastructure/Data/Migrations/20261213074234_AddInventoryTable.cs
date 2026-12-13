//using System;
//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace ECommerce.Infrastructure.Data.Migrations
//{
//    /// <inheritdoc />
//    public partial class AddInventoryTable : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.CreateTable(
//                name: "Inventories",
//                columns: table => new
//                {
//                    InventoryId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    ProductId = table.Column<int>(type: "int", nullable: false),
//                    AvailableStock = table.Column<int>(type: "int", nullable: false),
//                    ReorderLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 5),
//                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Inventories", x => x.InventoryId);
//                    table.ForeignKey(
//                        name: "FK_Inventories_Products_ProductId",
//                        column: x => x.ProductId,
//                        principalTable: "Products",
//                        principalColumn: "ProductId",
//                        onDelete: ReferentialAction.Cascade);
//                });

//            migrationBuilder.CreateIndex(
//                name: "IX_Inventories_ProductId",
//                table: "Inventories",
//                column: "ProductId",
//                unique: true);
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropTable(
//                name: "Inventories");
//        }
//    }
//} 






using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AvailableStock = table.Column<int>(type: "int", nullable: false),
                    ReorderLevel = table.Column<int>(type: "int", nullable: false, defaultValue: 5),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.InventoryId);
                    table.ForeignKey(
                        name: "FK_Inventories_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_ProductId",
                table: "Inventories",
                column: "ProductId",
                unique: true);

            // Preserve existing product stock while migrating to Inventory.
            migrationBuilder.Sql(
                """
                INSERT INTO Inventories
                    (ProductId, AvailableStock, ReorderLevel, LastUpdated)
                SELECT
                    ProductId,
                    StockQuantity,
                    5,
                    GETUTCDATE()
                FROM Products;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inventories");
        }
    }
}

