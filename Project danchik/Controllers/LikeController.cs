using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project_danchik.Models;
using Project_danchik.Repository;

namespace Project_danchik.Controllers
{
    [Authorize]
    public class LikeController : Controller
    {
        private readonly ILikeRepository _likeRepository;
        private readonly IRecipeRepository _recipeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        public LikeController(ILikeRepository likeRepository, IRecipeRepository recipeRepository, UserManager<ApplicationUser> userManager)
        {
            _likeRepository = likeRepository;
            _recipeRepository = recipeRepository;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var savedPosts = await _likeRepository.GetLikedRecipesAsync(user.Id);
            return View(savedPosts);
        }

        [HttpPost]
        public async Task<IActionResult> LikeRecipe(int RecipeId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            var Recipe = await _recipeRepository.GetRecipeByIdAsync(RecipeId);
            if (Recipe == null)
            {
                return NotFound();
            }
            var isLiked = await _likeRepository.IsLikedAsync(user.Id, RecipeId);
            if (!isLiked)
            {
                var like = new LikeModel { UserId = user.Id, RecipeId = RecipeId };
                await _likeRepository.AddLikeAsync(like);
            }
            return RedirectToAction("Index", "Recipe");
        }

        public async Task<IActionResult> UnlikeRecipe(int RecipeId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            var Recipe = await _recipeRepository.GetRecipeByIdAsync(RecipeId);
            if (Recipe == null)
            {
                return NotFound();
            }
            var isLiked = await _likeRepository.GetLikeAsync(user.Id, RecipeId);
            if (isLiked != null)
            {
                await _likeRepository.RemoveLikeAsync(isLiked);
            }
            return RedirectToAction("Index", "Recipe");
        }
    }
}
