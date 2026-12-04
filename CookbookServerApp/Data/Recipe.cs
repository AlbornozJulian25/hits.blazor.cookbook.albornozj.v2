using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CookbookServerApp.Data
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название рецепта")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Введите описание и шаги приготовления")]
        public string? Description { get; set; }
        public string? Category { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

    }
}
