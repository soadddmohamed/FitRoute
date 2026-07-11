using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;

namespace FitRoute.Controllers
{
    public class TrainerDashboardController : BaseController
    {
        public TrainerDashboardController(ApplicationDbContext db) : base(db) { }

        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var trainerId = CurrentUserId.Value;

            var assignedMembers = await Db.Users
                .Where(u => u.TrainerId == trainerId && u.Role == RoleType.Member)
                .ToListAsync();

            ViewBag.AssignedCount = assignedMembers.Count;

            return View(assignedMembers);
        }
    }
}