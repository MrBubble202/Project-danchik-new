using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Project_danchik.Data;
using Project_danchik.Models;
using Project_danchik.Models.ViewModels;
using Project_danchik.Repository;
using System.Xml.Linq;

namespace Project_danchik.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly ILikeRepository _likeRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private int CurrentUserId() => int.Parse(_userManager.GetUserId(User)!);
        private bool IsAdmin() => User.IsInRole("Admin");

        public RecipeController(IRecipeRepository recipeRepository,ILikeRepository likeRepository, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _recipeRepository = recipeRepository;
            _likeRepository = likeRepository;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var recipes = await _recipeRepository.GetAllRecipesAsync();
            var user = await _userManager.GetUserAsync(User);
            var result = new List<RecipeViewModel>();
            foreach (var recipe in recipes)
            {
                var isLiked = await _likeRepository.IsLikedAsync(user.Id, recipe.Id);
                var likeCount = await _likeRepository.GetLikeCountAsync(recipe.Id);
                result.Add(new RecipeViewModel
                {
                    Recipe = recipe,
                    IsLikedByCurrentUser = isLiked,
                    LikeCount = likeCount
                });
            }
            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RecipeEditCreateViewModel Recipe)
        {
            if (!ModelState.IsValid)
            {
                return View(Recipe);
            }

            string? imagePath = null;
            if (Recipe.ImageFile != null && Recipe.ImageFile.Length > 0)
            {
                var fileName = Path.GetFileName(Recipe.ImageFile.FileName);
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads");
                Directory.CreateDirectory(uploadsPath);
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Recipe.ImageFile.CopyToAsync(stream);
                }
                imagePath = "/Uploads/" + fileName;
            }
            var user = await _userManager.GetUserAsync(User);

            var recipe = new RecipeModel
            {
                DishName = Recipe.DishName,
                Description = Recipe.Description,
                Ingredients = Recipe.Ingredients,
                Instructions = Recipe.Instructions,
                UserId = user.Id, /// Assumes user is not null
                CreatedDate = DateTime.UtcNow,
                ImagePath = imagePath
            };
            await _recipeRepository.AddRecipeAsync(recipe);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> GetRecipe(int id)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            var user = await _userManager.GetUserAsync(User);
            if (recipe == null || recipe.UserId != user.Id )
            {
                return Forbid();
            }
            return View(recipe);
        }

        private static bool IsAllowedImageExtension(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext is ".jpg" or ".jpeg" or ".png" or ".gif";
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, RecipeEditCreateViewModel model)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid) return View(model);
            if (!(IsAdmin() || recipe.UserId == CurrentUserId())) return Forbid();

            if (model.ImageFile is { Length: > 0 })
            {
                if (!IsAllowedImageExtension(model.ImageFile.FileName))
                    ModelState.AddModelError(nameof(model.ImageFile), "Only .jpg / .jpeg / .png / .gif files are allowed");
                if (model.ImageFile.Length > 2 * 1024 * 1024)
                    ModelState.AddModelError(nameof(model.ImageFile), "File size must be ≤ 2 MB");
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ImageFile.FileName)}";
                await using var fs = new FileStream(Path.Combine(uploads, fileName), FileMode.Create);
                await model.ImageFile.CopyToAsync(fs);
                recipe.ImagePath = "/Uploads/" + fileName;
            }

            recipe.DishName = model.DishName;
            recipe.Description = model.Description;
            recipe.Ingredients = model.Ingredients;
            recipe.Instructions = model.Instructions;
                
            await _recipeRepository.UpdateRecipeAsync(recipe);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            var viewModel = new RecipeEditCreateViewModel
            {
                Id = id,
                DishName = recipe.DishName,
                Description = recipe.Description,
                Ingredients = recipe.Ingredients,
                Instructions = recipe.Instructions
            };
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            var isOwner = recipe.UserId == CurrentUserId();
            if (!isOwner && !IsAdmin())
            {
                return Forbid();
            }
            return View(recipe);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            var isOwner = recipe.UserId == CurrentUserId();
            if (!isOwner && !IsAdmin())
            {
                return Forbid();
            }
            await _recipeRepository.DeleteRecipeAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            var user = await _userManager.GetUserAsync(User);
            var isLiked = await _likeRepository.IsLikedAsync(user.Id, recipe.Id);
            var LikeCount = await _likeRepository.GetLikeCountAsync(recipe.Id);

            var model = new RecipeDetailsViewModel
            {
                Recipe = recipe,
                IsLikedByCurrentUser = isLiked,
                LikeCount = LikeCount,
            };
            return View(model);
        }
    }
}
