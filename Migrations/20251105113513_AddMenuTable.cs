using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class AddMenuTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 100, nullable: false),
                    Url = table.Column<string>(maxLength: 200, nullable: true),
                    Icon = table.Column<string>(maxLength: 100, nullable: true),
                    PermissionKey = table.Column<string>(maxLength: 100, nullable: true),
                    ParentId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Menus_Menus_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Menus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 1, "fa fa-image", null, null, "Slider", null });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[] { 4, "fa fa-box", null, null, "Products", null });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Icon", "ParentId", "PermissionKey", "Title", "Url" },
                values: new object[,]
                {
                    { 2, null, 1, "Slider.Index", "All Sliders", "/Admin/Slider/Index" },
                    { 3, null, 1, "Slider.Create", "Add Slider", "/Admin/Slider/Create" },
                    { 5, null, 4, "Product.Index", "All Products", "/Admin/Product/Index" },
                    { 6, null, 4, "Product.Create", "Add Product", "/Admin/Product/Create" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Menus_ParentId",
                table: "Menus",
                column: "ParentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Menus");
        }
    }
}
