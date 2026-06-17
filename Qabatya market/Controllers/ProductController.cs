using Microsoft.AspNetCore.Mvc;
using Qabatya_market.Models;

namespace Qabatya_market.Controllers
{
    public class ProductController : Controller
    {
        private MarketContext _context { get; set; }

        public ProductController(MarketContext context)
            => _context = context;

        public IActionResult Fruits()
        {
            var products = _context.Products
                .Where(p => p.CategoryId == 1)
                .ToList();

            return View("ProductsList" , products);
        }

        public IActionResult Vegetables()
        {
            var products = _context.Products
                .Where(p => p.CategoryId == 2)
                .ToList();

            return View("ProductsList", products);
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.ProductId == id);

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.Remove("Category");
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();

                if (product.CategoryId == 1)
                {
                    return RedirectToAction("Fruits");
                }
                else
                {
                    return RedirectToAction("Vegetables");
                }
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var product = _context.Products
                .FirstOrDefault(p => p.ProductId == id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();

                if (product.CategoryId == 1)
                {
                    return RedirectToAction("Fruits");
                }
                else
                {
                    return RedirectToAction("Vegetables");
                }
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var product = _context.Products
                .FirstOrDefault(p => p.ProductId == id);

            return View(product);
        }

        [HttpPost]
        public IActionResult Delete(Product product)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            if (product.CategoryId == 1)
            {
                return RedirectToAction("Fruits");
            }
            else
            {
                return RedirectToAction("Vegetables");
            }
        }

        public IActionResult Search(string name)
        {
            var products = _context.Products
                .Where(p => p.ProductName.Contains(name))
                .ToList();

            return View("ProductsList", products);
        }
    }
}