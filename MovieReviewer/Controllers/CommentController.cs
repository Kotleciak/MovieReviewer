using Microsoft.AspNetCore.Mvc;

namespace MovieReviewer.Controllers
{
    public class CommentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
