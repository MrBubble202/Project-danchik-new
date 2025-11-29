using Microsoft.EntityFrameworkCore;
using Project_danchik.Data;
using Project_danchik.Models;

namespace Project_danchik.Repository
{
    public class LikeRepository : ILikeRepository
    {
        public readonly ApplicationDbContext _context;
        public LikeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddLikeAsync(LikeModel Like)
        {
            _context.Likes.Add(new LikeModel
            {
                UserId = Like.UserId,
                RecipeId = Like.RecipeId
            });
            await _context.SaveChangesAsync();
        }

        public async Task<LikeModel> GetLikeAsync(int UserId, int RecipeId)
        {
            return await _context.Likes.FirstOrDefaultAsync(like => like.UserId == UserId && like.RecipeId == RecipeId);
        }

        public async Task<int> GetLikeCountAsync(int RecipeId)
        {
            return await _context.Likes.CountAsync(like => like.RecipeId == RecipeId);
        }

        public async Task<bool> IsLikedAsync(int UserId, int RecipeId)
        {
            return await _context.Likes.AnyAsync(like => like.UserId == UserId && like.RecipeId == RecipeId);
        }

        public async Task RemoveLikeAsync(LikeModel Like)
        {
            var savedLike = await _context.Likes.FirstOrDefaultAsync(l => l.UserId == Like.UserId && l.RecipeId == Like.RecipeId);
            if (savedLike != null)
            {
                _context.Likes.Remove(savedLike);
            }
            await _context.SaveChangesAsync();
        }
        public async Task<List<RecipeModel>> GetLikedRecipesAsync(int UserId)
        {
            return await _context.Likes
                .Where(l => l.UserId == UserId)
                .Include(l => l.Recipe).ThenInclude(r => r.User)
                .Select(l => l.Recipe)
                .ToListAsync();
        }
    }
}
