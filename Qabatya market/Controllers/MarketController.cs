using Microsoft.AspNetCore.Mvc;

namespace Qabatya_market.Controllers
{
    public class MarketController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}