namespace Project_danchik.Models.ViewModels
{
    public class RecipeEditCreateViewModel
    {
        public int Id { get; set; }
        public string DishName { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? ExistingImagePath { get; set; }

    }
}
