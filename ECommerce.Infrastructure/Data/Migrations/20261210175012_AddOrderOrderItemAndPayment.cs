//using System;
//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace ECommerce.Infrastructure.Data.Migrations
//{
//    /// <inheritdoc />
//    public partial class AddOrderOrderItemAndPayment : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.AddColumn<string>(
//                name: "ImageUrl",
//                table: "Products",
//                type: "nvarchar(500)",
//                maxLength: 500,
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "StockQuantity",
//                table: "Products",
//                type: "int",
//                nullable: false,
//                defaultValue: 0);

//            migrationBuilder.CreateTable(
//                name: "Users",
//                columns: table => new
//                {
//                    UserId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
//                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
//                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
//                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
//                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Users", x => x.UserId);
//                });

//            migrationBuilder.CreateTable(
//                name: "Carts",
//                columns: table => new
//                {
//                    CartId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    UserId = table.Column<int>(type: "int", nullable: false),
//                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
//                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Carts", x => x.CartId);
//                    table.ForeignKey(
//                        name: "FK_Carts_Users_UserId",
//                        column: x => x.UserId,
//                        principalTable: "Users",
//                        principalColumn: "UserId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateTable(
//                name: "Orders",
//                columns: table => new
//                {
//                    OrderId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    UserId = table.Column<int>(type: "int", nullable: false),
//                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
//                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
//                    OrderStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
//                    DeliveryAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Orders", x => x.OrderId);
//                    table.ForeignKey(
//                        name: "FK_Orders_Users_UserId",
//                        column: x => x.UserId,
//                        principalTable: "Users",
//                        principalColumn: "UserId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateTable(
//                name: "Wishlists",
//                columns: table => new
//                {
//                    WishlistId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    UserId = table.Column<int>(type: "int", nullable: false),
//                    ProductId = table.Column<int>(type: "int", nullable: false),
//                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Wishlists", x => x.WishlistId);
//                    table.ForeignKey(
//                        name: "FK_Wishlists_Products_ProductId",
//                        column: x => x.ProductId,
//                        principalTable: "Products",
//                        principalColumn: "ProductId",
//                        onDelete: ReferentialAction.Restrict);
//                    table.ForeignKey(
//                        name: "FK_Wishlists_Users_UserId",
//                        column: x => x.UserId,
//                        principalTable: "Users",
//                        principalColumn: "UserId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateTable(
//                name: "CartItems",
//                columns: table => new
//                {
//                    CartItemId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    CartId = table.Column<int>(type: "int", nullable: false),
//                    ProductId = table.Column<int>(type: "int", nullable: false),
//                    Quantity = table.Column<int>(type: "int", nullable: false),
//                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
//                    table.ForeignKey(
//                        name: "FK_CartItems_Carts_CartId",
//                        column: x => x.CartId,
//                        principalTable: "Carts",
//                        principalColumn: "CartId",
//                        onDelete: ReferentialAction.Restrict);
//                    table.ForeignKey(
//                        name: "FK_CartItems_Products_ProductId",
//                        column: x => x.ProductId,
//                        principalTable: "Products",
//                        principalColumn: "ProductId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateTable(
//                name: "OrderItems",
//                columns: table => new
//                {
//                    OrderItemId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    OrderId = table.Column<int>(type: "int", nullable: false),
//                    ProductId = table.Column<int>(type: "int", nullable: false),
//                    Quantity = table.Column<int>(type: "int", nullable: false),
//                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
//                    table.CheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
//                    table.ForeignKey(
//                        name: "FK_OrderItems_Orders_OrderId",
//                        column: x => x.OrderId,
//                        principalTable: "Orders",
//                        principalColumn: "OrderId",
//                        onDelete: ReferentialAction.Restrict);
//                    table.ForeignKey(
//                        name: "FK_OrderItems_Products_ProductId",
//                        column: x => x.ProductId,
//                        principalTable: "Products",
//                        principalColumn: "ProductId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateTable(
//                name: "Payments",
//                columns: table => new
//                {
//                    PaymentId = table.Column<int>(type: "int", nullable: false)
//                        .Annotation("SqlServer:Identity", "1, 1"),
//                    OrderId = table.Column<int>(type: "int", nullable: false),
//                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
//                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
//                    PaymentStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
//                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
//                    table.ForeignKey(
//                        name: "FK_Payments_Orders_OrderId",
//                        column: x => x.OrderId,
//                        principalTable: "Orders",
//                        principalColumn: "OrderId",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateIndex(
//                name: "IX_CartItems_ProductId",
//                table: "CartItems",
//                column: "ProductId");

//            migrationBuilder.CreateIndex(
//                name: "UQ_CartItems_Cart_Product",
//                table: "CartItems",
//                columns: new[] { "CartId", "ProductId" },
//                unique: true);

//            migrationBuilder.CreateIndex(
//                name: "UQ_Carts_UserId",
//                table: "Carts",
//                column: "UserId",
//                unique: true);

//            migrationBuilder.CreateIndex(
//                name: "IX_OrderItems_OrderId",
//                table: "OrderItems",
//                column: "OrderId");

//            migrationBuilder.CreateIndex(
//                name: "IX_OrderItems_ProductId",
//                table: "OrderItems",
//                column: "ProductId");

//            migrationBuilder.CreateIndex(
//                name: "IX_Orders_UserId",
//                table: "Orders",
//                column: "UserId");

//            migrationBuilder.CreateIndex(
//                name: "IX_Payments_OrderId",
//                table: "Payments",
//                column: "OrderId",
//                unique: true);

//            migrationBuilder.CreateIndex(
//                name: "UQ_Users_Email",
//                table: "Users",
//                column: "Email",
//                unique: true);

//            migrationBuilder.CreateIndex(
//                name: "IX_Wishlists_ProductId",
//                table: "Wishlists",
//                column: "ProductId");

//            migrationBuilder.CreateIndex(
//                name: "UQ_Wishlists_User_Product",
//                table: "Wishlists",
//                columns: new[] { "UserId", "ProductId" },
//                unique: true);
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropTable(
//                name: "CartItems");

//            migrationBuilder.DropTable(
//                name: "OrderItems");

//            migrationBuilder.DropTable(
//                name: "Payments");

//            migrationBuilder.DropTable(
//                name: "Wishlists");

//            migrationBuilder.DropTable(
//                name: "Carts");

//            migrationBuilder.DropTable(
//                name: "Orders");

//            migrationBuilder.DropTable(
//                name: "Users");

//            migrationBuilder.DropColumn(
//                name: "ImageUrl",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "StockQuantity",
//                table: "Products");
//        }
//    } 
//}   


using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderOrderItemAndPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OrderStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                    table.CheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}

