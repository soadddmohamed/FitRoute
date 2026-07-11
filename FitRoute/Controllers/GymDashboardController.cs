using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;

namespace FitRoute.Controllers
{
    public class GymDashboardController : BaseController
    {
        public GymDashboardController(ApplicationDbContext db) : base(db) { }

        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var gymId = CurrentGymId();
            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

            ViewBag.TotalMembers = await Db.Users.CountAsync(u => u.GymId == gymId && u.Role == RoleType.Member);
            ViewBag.ActiveTrainers = await Db.Users.CountAsync(u => u.GymId == gymId && u.Role == RoleType.Trainer && u.Status == UserStatus.Active);
            ViewBag.MonthlyIncome = await Db.Transactions
                .Where(t => t.GymId == gymId && t.Type == "Income" && t.TransactionDate >= monthStart)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;
            ViewBag.PendingFreezeRequests = await Db.FreezeRequests
                .Include(f => f.MemberMembership).ThenInclude(mm => mm.User)
                .CountAsync(f => f.MemberMembership.User.GymId == gymId && f.Status == ApprovalStatus.Pending);

            var trainers = await Db.Users
                .Where(u => u.GymId == gymId && u.Role == RoleType.Trainer)
                .ToListAsync();

            return View(trainers);
        }
    }
}