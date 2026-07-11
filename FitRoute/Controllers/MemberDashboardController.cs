using Microsoft.AspNetCore.Mvc;
using FitRoute.Data;

namespace FitRoute.Controllers
{
    public class MemberDashboardController : BaseController
    {
        public MemberDashboardController(ApplicationDbContext db) : base(db) { }

        // GET: /MemberDashboard
        public IActionResult Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            return View();
        }

        // GET: /MemberDashboard/FitnessPrograms
        public IActionResult FitnessPrograms()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            return View();
        }

        // GET: /MemberDashboard/NutritionPlans
        public IActionResult NutritionPlans()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            return View();
        }
    }
}