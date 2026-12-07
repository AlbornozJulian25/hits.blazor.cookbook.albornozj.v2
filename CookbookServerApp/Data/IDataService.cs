namespace CookbookServerApp.Data
{
    public interface IDataService
    {
        Task<List<Recipe>> GetRecipesAsync();
        Task SaveRecipeAsync(Recipe recipe);
        Task<Recipe> GetRecipeAsync(int id);
        Task DeleteRecipeAsync(int id);
    }
}
