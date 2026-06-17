using Microsoft.AspNetCore.Mvc;
using Qabatya_market.Models;

namespace Qabatya_market.Controllers
{
    public class AdminController : Controller
    {
        private MarketContext _context { get; set; }

        public AdminController(MarketContext context)
            => _context = context;

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var products = _context.Products.ToList();

            return View(products);
        }
    }
}