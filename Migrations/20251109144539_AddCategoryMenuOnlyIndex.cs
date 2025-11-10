using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class AddCategoryMenuOnlyIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 16, "fas fa-fw fa-tags", null, "Category.Index", "Category", "/Admin/Category/Index" });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Key", "Name" },
                values: new object[,]
                {
                    { 15, "Category.Index", "All Category" },
                    { 16, "Category.Create", "Add Category" },
                    { 17, "Category.Edit", "Edit Category" },
                    { 18, "Category.Delete", "Delete Category" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18);
        }
    }
}
