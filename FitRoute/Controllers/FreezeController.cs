using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;
using FitRoute.Models.ViewModels;

namespace FitRoute.Controllers
{
    public class FreezeController : BaseController
    {
        public FreezeController(ApplicationDbContext db) : base(db) { }

        // GET: /Freeze/MyRequests  (Member)
        public async Task<IActionResult> MyRequests()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var userId = CurrentUserId.Value;

            var requests = await Db.FreezeRequests
                .Include(f => f.MemberMembership).ThenInclude(mm => mm.MembershipPlan)
                .Where(f => f.MemberMembership.UserId == userId)
                .Select(f => new FreezeRequestViewModel
                {
                    FreezeRequestId = f.FreezeRequestId,
                    MemberMembershipId = f.MemberMembershipId,
                    MembershipName = f.MemberMembership.MembershipPlan.Name,
                    RequestDate = f.RequestDate,
                    Duration = f.Duration,
                    Status = f.Status
                }).ToListAsync();

            var activeMembership = await Db.MemberMemberships
                .Where(mm => mm.UserId == userId && mm.Status == ApprovalStatus.Approved)
                .FirstOrDefaultAsync();

            ViewBag.ActiveMembershipId = activeMembership?.MemberMembershipId;

            return View(requests);
        }

        // POST: /Freeze/Submit
        [HttpPost]
        public async Task<IActionResult> Submit(SubmitFreezeViewModel model)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var request = new FreezeRequest
            {
                MemberMembershipId = model.MemberMembershipId,
                Duration = model.Duration,
                RequestDate = DateTime.UtcNow,
                Status = ApprovalStatus.Pending
            };
            Db.FreezeRequests.Add(request);
            await Db.SaveChangesAsync();

            return RedirectToAction("MyRequests");
        }

        // GET: /Freeze/Review  (GymAdmin)
        public async Task<IActionResult> Review()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var gymId = CurrentGymId();

            var pending = await Db.FreezeRequests
                .Include(f => f.MemberMembership).ThenInclude(mm => mm.User)
                .Include(f => f.MemberMembership).ThenInclude(mm => mm.MembershipPlan)
                .Where(f => f.MemberMembership.User.GymId == gymId && f.Status == ApprovalStatus.Pending)
                .Select(f => new FreezeRequestViewModel
                {
                    FreezeRequestId = f.FreezeRequestId,
                    MemberMembershipId = f.MemberMembershipId,
                    MemberName = f.MemberMembership.User.FullName,
                    MembershipName = f.MemberMembership.MembershipPlan.Name,
                    RequestDate = f.RequestDate,
                    Duration = f.Duration,
                    Status = f.Status
                }).ToListAsync();

            return View(pending);
        }

        // POST: /Freeze/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var req = await Db.FreezeRequests.FirstOrDefaultAsync(f => f.FreezeRequestId == id);
            if (req != null)
            {
                req.Status = ApprovalStatus.Approved;
                await Db.SaveChangesAsync();
            }
            return RedirectToAction("Review");
        }

        // POST: /Freeze/Reject/5
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var req = await Db.FreezeRequests.FirstOrDefaultAsync(f => f.FreezeRequestId == id);
            if (req != null)
            {
                req.Status = ApprovalStatus.Rejected;
                await Db.SaveChangesAsync();
            }
            return RedirectToAction("Review");
        }
    }
}