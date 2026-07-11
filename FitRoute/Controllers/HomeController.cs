using Microsoft.AspNetCore.Mvc;

namespace FitRoute.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Membership()
        {
            return View();
        }

        public IActionResult Categories()
        {
            return View();
        }
    }
}