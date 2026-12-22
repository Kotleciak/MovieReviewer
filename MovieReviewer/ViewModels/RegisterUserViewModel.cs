using System.ComponentModel.DataAnnotations;
using MovieReviewer.Utility;

namespace MovieReviewer.ViewModels
{
    public class RegisterUserViewModel
    {
        [Required]
        [StringLength(32, MinimumLength = 3)]
        public string NickName { get; set; }

        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        [StringLength(40, MinimumLength = 8)]
        public string Email { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [StringLength(80, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string RepeatPassword { get; set; }

        [ImageDimensions(1024, 1024)]
        public IFormFile ProfilePicture { get; set; }
    }
}
