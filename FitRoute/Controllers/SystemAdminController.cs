using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;
using FitRoute.Models.ViewModels;

namespace FitRoute.Controllers
{
    public class SystemAdminController : BaseController
    {
        public SystemAdminController(ApplicationDbContext db) : base(db) { }

        private bool IsSystemAdmin()
        {
            var u = CurrentUser();
            return u != null && u.Role == RoleType.SystemAdmin;
        }

        // GET: /SystemAdmin
        public IActionResult Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            return View();
        }

        // ---------------- GYM APPROVALS ----------------

        // GET: /SystemAdmin/PendingGyms
        public async Task<IActionResult> PendingGyms()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var gyms = await Db.Gyms.IgnoreQueryFilters()
                .Where(g => g.Status == GymStatus.PendingApproval)
                .Select(g => new PendingGymViewModel
                {
                    GymId = g.GymId,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    CreatedDate = g.CreatedDate,
                    Status = g.Status
                }).ToListAsync();

            return View(gyms);
        }

        // POST: /SystemAdmin/ApproveGym/5
        [HttpPost]
        public async Task<IActionResult> ApproveGym(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var gym = await Db.Gyms.IgnoreQueryFilters().FirstOrDefaultAsync(g => g.GymId == id);
            if (gym != null)
            {
                gym.Status = GymStatus.ApprovedWaitingSubscription;

                var gymAdmin = await Db.Users.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(u => u.GymId == id && u.Role == RoleType.GymAdmin);
                if (gymAdmin != null)
                {
                    gymAdmin.Status = UserStatus.Active;

                    Db.Notifications.Add(new Notification
                    {
                        UserId = gymAdmin.UserId,
                        Title = "Gym Approved",
                        Message = "Your gym has been approved. Please choose a subscription plan to activate it.",
                        Status = false
                    });
                }

                await Db.SaveChangesAsync();
            }

            return RedirectToAction("PendingGyms");
        }

        // POST: /SystemAdmin/RejectGym/5
        [HttpPost]
        public async Task<IActionResult> RejectGym(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var gym = await Db.Gyms.IgnoreQueryFilters().FirstOrDefaultAsync(g => g.GymId == id);
            if (gym != null)
            {
                gym.Status = GymStatus.Rejected;

                var gymAdmin = await Db.Users.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(u => u.GymId == id && u.Role == RoleType.GymAdmin);
                if (gymAdmin != null)
                {
                    gymAdmin.Status = UserStatus.Suspended;

                    Db.Notifications.Add(new Notification
                    {
                        UserId = gymAdmin.UserId,
                        Title = "Gym Rejected",
                        Message = "Your gym registration request was rejected.",
                        Status = false
                    });
                }

                await Db.SaveChangesAsync();
            }

            return RedirectToAction("PendingGyms");
        }

        // ---------------- GYM PAYMENT / SUBSCRIPTION APPROVALS ----------------

        // GET: /SystemAdmin/PendingPayments
        public async Task<IActionResult> PendingPayments()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var payments = await Db.GymPayments
                .Include(p => p.GymSubscription).ThenInclude(gs => gs.Gym)
                .Include(p => p.GymSubscription).ThenInclude(gs => gs.SubscriptionPlan)
                .Where(p => p.Status == ApprovalStatus.Pending)
                .Select(p => new PendingGymPaymentViewModel
                {
                    GymPaymentId = p.GymPaymentId,
                    GymSubscriptionId = p.GymSubscriptionId,
                    GymName = p.GymSubscription.Gym.Name,
                    PlanName = p.GymSubscription.SubscriptionPlan.Name,
                    Amount = p.Amount,
                    Receipt = p.Receipt,
                    PaymentDate = p.PaymentDate,
                    Status = p.Status
                }).ToListAsync();

            return View(payments);
        }

        // POST: /SystemAdmin/ApprovePayment/5
        [HttpPost]
        public async Task<IActionResult> ApprovePayment(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var payment = await Db.GymPayments
                .Include(p => p.GymSubscription).ThenInclude(gs => gs.Gym)
                .Include(p => p.GymSubscription).ThenInclude(gs => gs.SubscriptionPlan)
                .FirstOrDefaultAsync(p => p.GymPaymentId == id);

            if (payment != null)
            {
                payment.Status = ApprovalStatus.Approved;

                var sub = payment.GymSubscription;
                sub.Status = ApprovalStatus.Approved;
                sub.StartDate = DateTime.UtcNow;
                sub.EndDate = DateTime.UtcNow.AddDays(sub.SubscriptionPlan.Duration);

                sub.Gym.Status = GymStatus.Active;
                sub.Gym.SubscriptionStatus = true;

                var gymAdmin = await Db.Users.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(u => u.GymId == sub.GymId && u.Role == RoleType.GymAdmin);
                if (gymAdmin != null)
                {
                    Db.Notifications.Add(new Notification
                    {
                        UserId = gymAdmin.UserId,
                        Title = "Payment Approved",
                        Message = "Your subscription payment was approved. Your gym is now Active.",
                        Status = false
                    });
                }

                await Db.SaveChangesAsync();
            }

            return RedirectToAction("PendingPayments");
        }

        // POST: /SystemAdmin/RejectPayment/5
        [HttpPost]
        public async Task<IActionResult> RejectPayment(int id)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!IsSystemAdmin()) return Forbid();

            var payment = await Db.GymPayments
                .Include(p => p.GymSubscription).ThenInclude(gs => gs.Gym)
                .FirstOrDefaultAsync(p => p.GymPaymentId == id);

            if (payment != null)
            {
                payment.Status = ApprovalStatus.Rejected;

                var gymAdmin = await Db.Users.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(u => u.GymId == payment.GymSubscription.GymId && u.Role == RoleType.GymAdmin);
                if (gymAdmin != null)
                {
                    Db.Notifications.Add(new Notification
                    {
                        UserId = gymAdmin.UserId,
                        Title = "Payment Rejected",
                        Message = "Your subscription payment was rejected. Please upload another receipt.",
                        Status = false
                    });
                }

                await Db.SaveChangesAsync();
            }

            return RedirectToAction("PendingPayments");
        }
    }
}