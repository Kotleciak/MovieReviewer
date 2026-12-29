using Microsoft.AspNetCore.Mvc;
using MovieReviewer.DTOs;
using MovieReviewer.ViewModels;

namespace MovieReviewer.Controllers
{
    public class CommentController : Controller
    {
        [HttpGet]
        public IActionResult GetComments(string movieName, int page)
        {
            throw new NotImplementedException();
        }
        [HttpDelete]
        public IActionResult DeleteComment(int commentId)
        {
            throw new NotImplementedException();
        }
        [HttpPost]
        public IActionResult CreateComment(CreateCommentViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}
