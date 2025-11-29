namespace Project_danchik.Models
{
    public class LikeModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int RecipeId { get; set; }
        public RecipeModel Recipe { get; set; }
    }
}
