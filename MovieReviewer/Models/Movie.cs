using System.ComponentModel.DataAnnotations;

namespace MovieReviewer.Models
{
    public class Movie
    {
        [Required]
        [Key]
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public decimal Rating { get; set; }
    }
}
