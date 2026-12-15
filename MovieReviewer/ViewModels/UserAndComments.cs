using MovieReviewer.DTOs;

namespace MovieReviewer.ViewModels
{
    public class UserAndComments
    {
        public LoggedUser User { get; set; }
        public List<CommentDTO> Comments { get; set; }
    }
}
