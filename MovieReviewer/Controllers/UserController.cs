using Microsoft.AspNetCore.Mvc;

namespace MovieReviewer.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
