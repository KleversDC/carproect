using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Mileage = table.Column<int>(type: "int", nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transmission = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_CarCategories_CarCategoryId",
                        column: x => x.CarCategoryId,
                        principalTable: "CarCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CarCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Sedan" },
                    { 2, "SUV" },
                    { 3, "Electric" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "CarCategoryId", "FuelType", "ImageUrl", "Make", "Mileage", "Model", "Price", "Transmission", "Year" },
                values: new object[,]
                {
                    { 1, 2, "Diesel", "https://www.bmw.ua/content/dam/bmw/marketBMWCOM/bmwcom/categories/X_Series/X5/bmw-x5-sp-desktop.jpg", "BMW", 30000, "X5", 45000m, "Automatic", 2020 },
                    { 2, 3, "Electric", "https://tesla-cdn.thron.com/delivery/public/image/tesla/84e2a2d4-6e4a-4d36-bf7d-2fafd79579a8/bvlatuR/std/0x0/Model-3-Main-Hero-Desktop-LHD", "Tesla", 10000, "Model 3", 55000m, "Automatic", 2022 },
                    { 3, 1, "Petrol", "https://www.toyota.com/imgix/responsive/images/gallery/photos-videos/2022/camry/2022-camry-gallery-exterior-04.jpg", "Toyota", 60000, "Camry", 25000m, "Automatic", 2019 },
                    { 4, 2, "Petrol", "https://www.audi.com/content/dam/ci/Images/Models/Audi-Q7.png", "Audi", 20000, "Q7", 60000m, "Automatic", 2021 },
                    { 5, 3, "Electric", "https://www.nissanusa.com/content/dam/Nissan/us/vehicles/leaf/2023/overview/2023-nissan-leaf-overview.jpg", "Nissan", 40000, "Leaf", 20000m, "Automatic", 2020 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_CarCategoryId",
                table: "Cars",
                column: "CarCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "CarCategories");
        }
    }
}
