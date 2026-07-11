using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitRoute.Data;
using FitRoute.Models;
using FitRoute.Models.ViewModels;

namespace FitRoute.Controllers
{
    public class FinanceController : BaseController
    {
        public FinanceController(ApplicationDbContext db) : base(db) { }

        // GET: /Finance
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");

            var gymId = CurrentGymId();

            var transactions = await Db.Transactions
                .Where(t => t.GymId == gymId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            ViewBag.TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
            ViewBag.TotalExpense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);

            return View(transactions);
        }

        // GET: /Finance/Create
        public IActionResult Create()
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            return View(new TransactionCreateViewModel());
        }

        // POST: /Finance/Create
        [HttpPost]
        public async Task<IActionResult> Create(TransactionCreateViewModel model)
        {
            if (!IsLoggedIn) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);

            var transaction = new Transaction
            {
                GymId = CurrentGymId().Value,
                Type = model.Type,
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod,
                Category = model.Category,
                TransactionDate = DateTime.UtcNow
            };
            Db.Transactions.Add(transaction);
            await Db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}