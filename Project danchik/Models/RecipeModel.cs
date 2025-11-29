namespace Project_danchik.Models
{
    public class RecipeModel
    {
        public int Id { get; set; }
        public string DishName { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }
        public DateTime CreatedDate { get; set; }

        public string ImagePath { get; set; } //?

        public int UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
