namespace Project_danchik.Models.ViewModels
{
    public class RecipeViewModel
    {
        public RecipeModel Recipe { get; set; }
        public int LikeCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public bool IsSavedByCurrentUser { get; set; }
    }
}
