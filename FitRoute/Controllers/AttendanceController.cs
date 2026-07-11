using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;
using FitRoute.Models.ViewModels;

namespace FitRoute.Controllers
{
    public class AttendanceController : BaseController
    {
        public AttendanceController(ApplicationDbContext db) : base(db) { }

        // GET: /Attendance
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var gymId = CurrentGymId();
            var today = DateTime.UtcNow.Date;

            var members = await Db.Users
                .Where(u => u.GymId == gymId && u.Role == RoleType.Member)
                .ToListAsync();

            var todaysAttendance = await Db.Attendances
                .Where(a => a.CheckIn.Date == today && members.Select(m => m.UserId).Contains(a.MemberId))
                .ToListAsync();

            var rows = members.Select(m =>
            {
                var att = todaysAttendance.Where(a => a.MemberId == m.UserId)
                                           .OrderByDescending(a => a.CheckIn)
                                           .FirstOrDefault();
                return new AttendanceRowViewModel
                {
                    MemberId = m.UserId,
                    MemberName = m.FullName,
                    AttendanceId = att?.AttendanceId,
                    CheckIn = att?.CheckIn,
                    CheckOut = att?.CheckOut,
                    Status = att == null ? "Not Checked In" : (att.CheckOut == null ? "Checked In" : "Checked Out")
                };
            }).ToList();

            return View(rows);
        }

        // POST: /Attendance/CheckIn/5
        [HttpPost]
        public async Task<IActionResult> CheckIn(int memberId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var attendance = new Attendance
            {
                MemberId = memberId,
                ReceptionistId = CurrentUserId.Value,
                CheckIn = DateTime.UtcNow,
                Method = "Manual",
                Status = "Checked In"
            };
            Db.Attendances.Add(attendance);
            await Db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // POST: /Attendance/CheckOut/5
        [HttpPost]
        public async Task<IActionResult> CheckOut(int attendanceId)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var attendance = await Db.Attendances.FirstOrDefaultAsync(a => a.AttendanceId == attendanceId);
            if (attendance != null)
            {
                attendance.CheckOut = DateTime.UtcNow;
                attendance.Status = "Checked Out";
                await Db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}