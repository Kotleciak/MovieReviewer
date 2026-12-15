using MovieReviewer.DTOs;

namespace MovieReviewer.ViewModels
{
    public class MovieAndComments
    {
        public MovieDTO Movie { get; set; }
        public List<CommentDTO> Comments { get; set; }
    }
}
