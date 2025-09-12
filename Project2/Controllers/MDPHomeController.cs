using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Project2.Models;

namespace Project2.Controllers
{
    public class MDPHomeController : Controller
    {
        private readonly ILogger<MDPHomeController> _logger;

        public MDPHomeController(ILogger<MDPHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult MDPIndex()
        {
            return View();
        }

        public IActionResult MDPAbout()
        {
            return View();
        }

        public IActionResult MDPDetails(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Users", new { returnUrl = Url.Action("MDPDetails", "MDPHome", new { id = id }) });
            }

            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult MDPCart()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Users", new { returnUrl = Url.Action("MDPCart", "MDPHome") });
            }

            return View();
        }

        public IActionResult ChiTietDonHang(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (userId == null)
            {
                return RedirectToAction("Login", "Users", new { returnUrl = Url.Action("ChiTietDonHang", "MDPHome", new { id = id }) });
            }

            if (role != "admin" && role != "manager")
            {
                return RedirectToAction("MDPIndex");
            }

            ViewBag.OrderId = id;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
