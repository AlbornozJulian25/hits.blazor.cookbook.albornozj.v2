using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CookbookServerApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Recipe>().HasData(
                new Recipe
                {
                    Id = 1,
                    Title = "Рис с уткой",
                    Description = "Пожарить мясо утки с луком и чесноком. Добавить кинзу, пиво, рис и воду. Варить 20 минуты до готовности.",
                    Category = "Обед",
                    CreatedDate = new DateTime(2026, 12, 1)
                },
                new Recipe
                {
                    Id = 2,
                    Title = "Паэлья",
                    Description = "Обжарить курицу и морепродукты на сковороде. Добавить рис, шафран и бульон. Готовить 25 минуты без крышки.",
                    Category = "Обед",
                    CreatedDate = new DateTime(2026, 12, 2)
                },
                new Recipe
                {
                    Id = 3,
                    Title = "Свинина барбекю",
                    Description = "Нарезать свинину и смазать соусом барбекю. Запекать в духовке 40 минуты до румяной корочки.",
                    Category = "Ужин",
                    CreatedDate = new DateTime(2026, 12, 3)
                }
            );

            builder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, RecipeId = 1, Name = "Утка", Quantity = "500 г" },
                new Ingredient { Id = 2, RecipeId = 1, Name = "Рис", Quantity = "300 г" },
                new Ingredient { Id = 3, RecipeId = 1, Name = "Кинза", Quantity = "1 пучок" },
                new Ingredient { Id = 4, RecipeId = 1, Name = "Темное пиво", Quantity = "100 мл" },
                new Ingredient { Id = 5, RecipeId = 2, Name = "Рис", Quantity = "250 г" },
                new Ingredient { Id = 6, RecipeId = 2, Name = "Курица", Quantity = "300 г" },
                new Ingredient { Id = 7, RecipeId = 2, Name = "Морепродукты", Quantity = "200 г" },
                new Ingredient { Id = 8, RecipeId = 2, Name = "Шафран", Quantity = "1 щепотка" },
                new Ingredient { Id = 9, RecipeId = 3, Name = "Свинина", Quantity = "600 г" },
                new Ingredient { Id = 10, RecipeId = 3, Name = "Соус барбекю", Quantity = "100 мл" },
                new Ingredient { Id = 11, RecipeId = 3, Name = "Чеснок", Quantity = "2 зубчика" }
            );
        }
    }
}
