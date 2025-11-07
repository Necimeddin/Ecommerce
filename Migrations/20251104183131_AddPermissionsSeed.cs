using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class AddPermissionsSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[,]
                {
                    { 1, "Slider.Index", "All Slider" },
                    { 2, "Slider.Create", "Add Slider" },
                    { 3, "Slider.Edit", "Edit Slider" },
                    { 4, "Slider.Delete", "Delete Slider" },
                    { 5, "Product.Index", "All Product" },
                    { 6, "Product.Create", "Add Product" },
                    { 7, "Product.Edit", "Edit Product" },
                    { 8, "Product.Delete", "Delete Product" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
