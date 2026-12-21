using MovieReviewer.DTOs;
using MovieReviewer.Models;
using MovieReviewer.ViewModels;

namespace MovieReviewer.Services
{
    public interface ICommentService
    {
        CommentDTO CreateComment(Comment comment);
        MovieAndComments GetComments(string title);
        void DeleteComment(int commentId);
    }
}
