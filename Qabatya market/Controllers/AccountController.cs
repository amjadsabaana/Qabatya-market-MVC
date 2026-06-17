using Microsoft.AspNetCore.Mvc;
using Qabatya_market.Models;
namespace Qabatya_market.Controllers
{
    public class AccountController : Controller
    {
        private MarketContext _context { get; set; }

        public AccountController(MarketContext context) => _context = context;

        [HttpGet]
        public IActionResult Login()
        {

            return View();

        }
        [HttpPost]
        public IActionResult Login(User uu)
        {

            {
                var user = _context.Users
                    .FirstOrDefault(u => u.Username == uu.Username
                                      && u.Password == uu.Password);

                if (user != null)
                {
                    HttpContext.Session.SetInt32("UserId", user.UserId);

                    HttpContext.Session.SetString("Username", user.Username);

                    HttpContext.Session.SetString("Role", user.Role);

                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Market");
                    }
                    ;
                }

                ViewBag.Error = "Invalid Username or Password";

                return View(uu);
            }




        }
        [HttpGet]
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]

        public IActionResult Register(User uu)
        {
            uu.Role = "User";

            ModelState.Remove("Role"); //(amjad)مشكلة طويلة تم حلها بهذه الطريقة بالنهاية 


            if (ModelState.IsValid)
                {
                    var existingUser = _context.Users
                        .FirstOrDefault(u => u.Username == uu.Username);

                    if (existingUser != null)
                    {
                        ModelState.AddModelError("Username", "This username is already used");
                        return View(uu);
                    }

                    

                    _context.Users.Add(uu);
                    _context.SaveChanges();

                    return RedirectToAction("Login");
                }




           



            return View(uu);
            }



        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _context.Users
                .FirstOrDefault(u => u.UserId == userId);

            return View(user);
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");

        }



        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }




        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);

            if (user.Password != currentPassword)
            {
                ViewBag.Error = "Current password is incorrect";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New password and confirm password do not match";
                return View();
            }

            user.Password = newPassword;

            _context.Users.Update(user);
            _context.SaveChanges();

            ViewBag.Message = "Password changed successfully";

            return View();
        }





    }
}