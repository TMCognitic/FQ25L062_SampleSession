using System.Diagnostics;
using FQ25L062_SampleSession.Helpers;
using FQ25L062_SampleSession.Models;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_SampleSession.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("FirstName", "Thierry");
            HttpContext.Session.SetGuid("Test", Guid.NewGuid());
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.FirstName = HttpContext.Session.GetString("FirstName");
            ViewBag.Guid = HttpContext.Session.GetGuid("Test");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
