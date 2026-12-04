using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CookbookServerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingredients_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "Category", "CreatedDate", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "Обед", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Пожарить мясо утки с луком и чесноком. Добавить кинзу, пиво, рис и воду. Варить 20 минуты до готовности.", "Рис с уткой" },
                    { 2, "Обед", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обжарить курицу и морепродукты на сковороде. Добавить рис, шафран и бульон. Готовить 25 минуты без крышки.", "Паэлья" },
                    { 3, "Ужин", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Нарезать свинину и смазать соусом барбекю. Запекать в духовке 40 минуты до румяной корочки.", "Свинина барбекю" }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name", "Quantity", "RecipeId" },
                values: new object[,]
                {
                    { 1, "Утка", "500 г", 1 },
                    { 2, "Рис", "300 г", 1 },
                    { 3, "Кинза", "1 пучок", 1 },
                    { 4, "Темное пиво", "100 мл", 1 },
                    { 5, "Рис", "250 г", 2 },
                    { 6, "Курица", "300 г", 2 },
                    { 7, "Морепродукты", "200 г", 2 },
                    { 8, "Шафран", "1 щепотка", 2 },
                    { 9, "Свинина", "600 г", 3 },
                    { 10, "Соус барбекю", "100 мл", 3 },
                    { 11, "Чеснок", "2 зубчика", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_RecipeId",
                table: "Ingredients",
                column: "RecipeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Recipes");
        }
    }
}
