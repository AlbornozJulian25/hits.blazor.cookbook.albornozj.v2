using Microsoft.EntityFrameworkCore;

namespace CookbookServerApp.Data
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<List<Recipe>> GetRecipesAsync()
        {
            return await context.Recipes
                .Include(r => r.Ingredients)
                .ToListAsync();
        }

        public async Task SaveRecipeAsync(Recipe recipe)
        {
            if (recipe.Id == 0)
            {
                recipe.CreatedDate = DateTime.Now;
                await context.Recipes.AddAsync(recipe);
            }
            else
            {
                var existing = await context.Recipes
                    .Include(r => r.Ingredients)
                    .FirstOrDefaultAsync(r => r.Id == recipe.Id);

                if (existing != null)
                {
                    existing.Title = recipe.Title;
                    existing.Description = recipe.Description;
                    existing.Category = recipe.Category;
                    existing.Ingredients = recipe.Ingredients;
                }
            }
            await context.SaveChangesAsync();
        }

        public async Task<Recipe> GetRecipeAsync(int id)
        {
            return await context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(r => r.Id == id) ?? new Recipe();
        }

        public async Task DeleteRecipeAsync(int id)
        {
            var recipe = await context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                context.Recipes.Remove(recipe);
                await context.SaveChangesAsync();
            }
        }
    }
}