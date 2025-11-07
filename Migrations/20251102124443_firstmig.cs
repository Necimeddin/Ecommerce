using Microsoft.EntityFrameworkCore.Migrations;

namespace Yeni_Porto_Demo.Migrations
{
    public partial class firstmig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banners",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 150, nullable: false),
                    SubTitle = table.Column<string>(maxLength: 150, nullable: true),
                    Discount = table.Column<string>(maxLength: 100, nullable: true),
                    Image = table.Column<string>(nullable: true),
                    ButtonText = table.Column<string>(nullable: true),
                    ButtonLink = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sliders",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrendWord = table.Column<string>(nullable: false),
                    DisCount = table.Column<string>(nullable: false),
                    Price = table.Column<int>(nullable: false),
                    Image = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sliders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StockCount = table.Column<int>(nullable: false),
                    Image = table.Column<string>(nullable: true),
                    IsHot = table.Column<bool>(nullable: false),
                    IsSale = table.Column<bool>(nullable: false),
                    DiscountPercent = table.Column<int>(nullable: false),
                    IsFeatured = table.Column<bool>(nullable: false),
                    Rating = table.Column<double>(nullable: false),
                    IsTopRated = table.Column<bool>(nullable: false),
                    IsBestSelling = table.Column<bool>(nullable: false),
                    CategoryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "DisCount", "Image", "Price", "TrendWord" },
                values: new object[] { 1, "70% off", "slide-1.png", 199, "Summer Sale" });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "DisCount", "Image", "Price", "TrendWord" },
                values: new object[] { 2, "40% off", "slide-2.jpg", 300, "Great Deals" });

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "DisCount", "Image", "Price", "TrendWord" },
                values: new object[] { 3, "30% off", "slide-3.jpg", 250, "New Arrivals" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Banners");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Sliders");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
