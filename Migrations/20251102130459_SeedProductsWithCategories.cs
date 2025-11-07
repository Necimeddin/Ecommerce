using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class SeedProductsWithCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Electronics" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[] { 2, "Accessories" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "DiscountPercent", "Image", "IsBestSelling", "IsFeatured", "IsHot", "IsSale", "IsTopRated", "Name", "OldPrice", "Price", "Rating", "StockCount" },
                values: new object[,]
                {
                    { 1, 1, null, 0, "product-2.jpg", false, true, false, false, false, "Battery Charger", null, 49m, 0.0, 0 },
                    { 2, 1, null, 0, "product-7.jpg", false, false, false, false, true, "Computer Mouse", null, 25m, 4.7999999999999998, 0 },
                    { 3, 2, null, 0, "product-9.jpg", true, false, false, false, false, "Bluetooth Speaker", null, 99m, 0.0, 0 },
                    { 4, 2, null, 0, "product-11.jpg", false, false, false, false, false, "Casual Note Bag", null, 59m, 4.2000000000000002, 0 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
