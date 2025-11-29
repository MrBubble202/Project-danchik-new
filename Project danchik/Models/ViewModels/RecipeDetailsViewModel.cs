namespace Project_danchik.Models.ViewModels
{
    public class RecipeDetailsViewModel
    {
        public RecipeModel Recipe { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public int LikeCount { get; set; }
    }
}
