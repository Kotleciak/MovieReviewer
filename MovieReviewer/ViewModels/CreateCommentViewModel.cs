using System.ComponentModel.DataAnnotations;

namespace MovieReviewer.ViewModels
{
    public class CreateCommentViewModel
    {
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        [DataType(DataType.MultilineText)]
        public string Text { get; set; }

        [Required]
        [Range(1, 10)]
        public decimal Rating { get; set; }
    }
}
