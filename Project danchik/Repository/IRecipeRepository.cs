using Project_danchik.Models;

namespace Project_danchik.Repository
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<RecipeModel>> GetAllRecipesAsync();
        Task<RecipeModel> GetRecipeByIdAsync(int id);
        Task AddRecipeAsync(RecipeModel recipe);
        Task UpdateRecipeAsync(RecipeModel recipe);
        Task DeleteRecipeAsync(int id);
    }
}
