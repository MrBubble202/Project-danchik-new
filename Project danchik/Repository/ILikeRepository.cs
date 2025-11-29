using Project_danchik.Models;

namespace Project_danchik.Repository
{
    public interface ILikeRepository
    {
        Task<bool> IsLikedAsync(int UserId, int RecipeId);
        Task<int> GetLikeCountAsync(int RecipeId);
        Task AddLikeAsync(LikeModel Like);
        Task RemoveLikeAsync(LikeModel Like);
        Task<LikeModel> GetLikeAsync(int UserId, int RecipeId);
        Task<List<RecipeModel>> GetLikedRecipesAsync(int UserId);
    }
}
