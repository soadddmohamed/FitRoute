using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;
using FitRoute.Models.Constants;
using FitRoute.Models.ViewModels;

namespace FitRoute.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ---------------- LOGIN ----------------
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Email == model.Username || u.FullName == model.Username);

            if (user == null)
            {
                ModelState.AddModelError("", "No account found with that username/email.");
                return View(model);
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            return RedirectToDashboard(user.Role);
        }

        // Single source of truth for role-based routing — matches your ORIGINAL controller names
        // SystemAdmin -> /SystemAdmin/Index
        // GymAdmin    -> /GymDashboard/Index
        // Trainer     -> /TrainerDashboard/Index
        // Member      -> /MemberDashboard/Index
        private IActionResult RedirectToDashboard(RoleType role)
        {
            switch (role)
            {
                case RoleType.SystemAdmin:
                    return RedirectToAction("Index", "SystemAdmin");
                case RoleType.GymAdmin:
                    return RedirectToAction("Index", "GymDashboard");
                case RoleType.Trainer:
                    return RedirectToAction("Index", "TrainerDashboard");
                case RoleType.Member:
                    return RedirectToAction("Index", "MemberDashboard");
                default:
                    return RedirectToAction("Index", "Home");
            }
        }

        // ---------------- TRAINEE (MEMBER) REGISTRATION ----------------
        [HttpGet]
        public IActionResult RegisterTrainee()
        {
            return View(new RegisterTraineeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterTrainee(RegisterTraineeViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            bool exists = await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Location = model.Location,
                HeightCm = model.HeightCm,
                WeightKg = model.WeightKg,
                Goal = model.Goal,
                MedicalConditions = model.MedicalConditions,
                Role = RoleType.Member,
                Status = UserStatus.Active,
                GymId = null
            };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            return RedirectToDashboard(user.Role);
        }

        // ---------------- GYM OWNER / COACH (TRAINER) REGISTRATION ----------------
        [HttpGet]
        public IActionResult RegisterPro(string role)
        {
            var model = new RegisterProViewModel { Role = role };
            return View(ViewNameFor(role), model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterPro(RegisterProViewModel model)
        {
            if (!ModelState.IsValid) return View(ViewNameFor(model.Role), model);

            bool exists = await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(ViewNameFor(model.Role), model);
            }

            if (model.Role == "Gym")
            {
                var gym = new Gym
                {
                    Name = model.Email.Split('@')[0] + "'s Gym",
                    Email = model.Email,
                    Status = GymStatus.PendingApproval,
                    SubscriptionStatus = false
                };
                _db.Gyms.Add(gym);
                await _db.SaveChangesAsync();

                var gymAdmin = new User
                {
                    GymId = gym.GymId,
                    FullName = model.Email.Split('@')[0],
                    Email = model.Email,
                    Role = RoleType.GymAdmin,
                    Status = UserStatus.PendingReview
                };
                gymAdmin.PasswordHash = _hasher.HashPassword(gymAdmin, model.Password);

                _db.Users.Add(gymAdmin);
                await _db.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", gymAdmin.UserId);
                HttpContext.Session.SetString("Role", gymAdmin.Role.ToString());
                TempData["DashMsg"] = "Your gym account is pending review. You will unlock the dashboard once our team approves your registration.";

                return RedirectToDashboard(gymAdmin.Role);
            }
            else // "Coach" -> Trainer
            {
                var trainer = new User
                {
                    GymId = null,
                    FullName = model.Email.Split('@')[0],
                    Email = model.Email,
                    Role = RoleType.Trainer,
                    Status = UserStatus.PendingReview
                };
                trainer.PasswordHash = _hasher.HashPassword(trainer, model.Password);

                _db.Users.Add(trainer);
                await _db.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", trainer.UserId);
                HttpContext.Session.SetString("Role", trainer.Role.ToString());
                TempData["DashMsg"] = "Your coach account is pending review. You will unlock the dashboard once our team approves your registration.";

                return RedirectToDashboard(trainer.Role);
            }
        }

        private string ViewNameFor(string role) => role == "Gym" ? "RegisterGymOwner" : "RegisterCoach";

        [HttpGet]
        public IActionResult PendingReview()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}