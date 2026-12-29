using Microsoft.AspNetCore.Mvc;
using MovieReviewer.ViewModels;

namespace MovieReviewer.Controllers
{
    public class MovieController : Controller
    {
        [HttpGet]
        public IActionResult GetMovie(string title)
        {
            throw new NotImplementedException();
        }
    }
}
