using Microsoft.AspNetCore.Mvc;

namespace MovieReviewer.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
