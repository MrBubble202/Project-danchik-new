using Microsoft.EntityFrameworkCore;
using Project_danchik.Data;
using Project_danchik.Models;

namespace Project_danchik.Repository
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly ApplicationDbContext _context; 
        public RecipeRepository(ApplicationDbContext context) 
        {
            _context = context;
        }

        public async Task AddRecipeAsync(RecipeModel recipe)
        {
            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRecipeAsync(int id)
        {
            var Recipe = await _context.Recipes.FindAsync(id);
            if (Recipe != null)
            {
                _context.Recipes.Remove(Recipe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RecipeModel>> GetAllRecipesAsync()
        {
           return await _context.Recipes.Include(r => r.User).ToListAsync();
        }

        public async Task<RecipeModel> GetRecipeByIdAsync(int id)
        {
            return await _context.Recipes.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task UpdateRecipeAsync(RecipeModel recipe)
        {
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
        }
    }
}
