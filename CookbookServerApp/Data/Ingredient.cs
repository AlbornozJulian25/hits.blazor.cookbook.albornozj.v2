using System.ComponentModel.DataAnnotations;
namespace CookbookServerApp.Data
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название ингредиента")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Укажите количество")]
        public string? Quantity { get; set; }

        public int RecipeId { get; set; }
        public Recipe? Recipe { get; set; }
    }
}
