using Microsoft.AspNetCore.Identity;

namespace Project_danchik.Models
{
    public class ApplicationUser:IdentityUser<int>
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime DateOfBirth { get; set; }

    }
}
