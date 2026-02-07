using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductDataApi.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "DateTime", "Description", "Name", "Price", "ProductType" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409), "bla bla bla", "iphone11", 300m, 1 },
                    { 2, new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409), "bla bla bla", "Iphone13", 400m, 1 },
                    { 3, new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409), "bla bla bla", "Iphone14", 500m, 1 },
                    { 4, new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409), "bla bla bla", "samsung s23", 500m, 3 },
                    { 5, new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409), "bla bla bla", "samsung note12", 300m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
