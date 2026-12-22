using System.ComponentModel.DataAnnotations;

namespace MovieReviewer.Models
{
    public class Comment
    {
        [Required]
        [Key]
        public int ID { get; set; }
        [Required]
        public int UserID { get; set; }
        [Required]
        public string Text { get; set; }
        [Required]
        public decimal Rating { get; set; }
        [Required]
        public string MovieTitle { get; set; }
    }
}
