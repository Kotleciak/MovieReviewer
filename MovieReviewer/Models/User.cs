using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MovieReviewer.Models
{
    public class User : IdentityUser
    {
        [Required]
        [Key]
        public int ID { get; set; }
        [Required]
        public string NickName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public bool EmailVerified { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string ProfilePicture { get; set; }
    }
}
