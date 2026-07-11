using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;

namespace FitRoute.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext Db;

        public BaseController(ApplicationDbContext db)
        {
            Db = db;
        }

        protected int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        protected User CurrentUser()
        {
            if (CurrentUserId == null) return null;
            return Db.Users.IgnoreQueryFilters().FirstOrDefault(u => u.UserId == CurrentUserId);
        }

        protected int? CurrentGymId()
        {
            var u = CurrentUser();
            return u?.GymId;
        }

        protected bool IsLoggedIn => CurrentUserId != null;
    }
}