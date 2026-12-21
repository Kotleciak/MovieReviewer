using System.ComponentModel.DataAnnotations;

namespace MovieReviewer.ViewModels
{
    public class LoginUserViewModel
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        [StringLength(40, MinimumLength = 8)]
        public string Email { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
