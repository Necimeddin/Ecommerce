using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class SeedMenus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "Icon",
                value: "fas fa-fw fa-images");

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { "fas fa-fw fa-box", null, null, "Product", null });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { "fas fa-fw fa-users", null, null, "Role", "/Admin/UserRole/Index" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Icon", "Title", "Url" },
                values: new object[] { "fas fa-fw fa-user-shield", "Role Permission", "/Admin/RolePermission/Index" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 1, "Slider.View", "All Sliders", "/Admin/Slider/Index" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 1, "Slider.Create", "Add Slide", "/Admin/Slider/Create" });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[,]
                {
                    { 7, null, 1, "Slider.Edit", "Edit Slide", "/Admin/Slider/Edit" },
                    { 8, null, 1, "Slider.Delete", "Delete Slide", "/Admin/Slider/Delete" },
                    { 9, null, 2, "Product.View", "All Products", "/Admin/Product/Index" },
                    { 10, null, 2, "Product.Create", "Add Product", "/Admin/Product/Create" },
                    { 11, null, 2, "Product.Edit", "Edit Product", "/Admin/Product/Edit" },
                    { 12, null, 2, "Product.Delete", "Delete Product", "/Admin/Product/Delete" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "Icon",
                value: "fa fa-image");

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { null, 1, "Slider.Index", "All Sliders", "/Admin/Slider/Index" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { null, 1, "Slider.Create", "Add Slider", "/Admin/Slider/Create" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Icon", "Title", "Url" },
                values: new object[] { "fa fa-box", "Products", null });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 4, "Product.Index", "All Products", "/Admin/Product/Index" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 4, "Product.Create", "Add Product", "/Admin/Product/Create" });
        }
    }
}
