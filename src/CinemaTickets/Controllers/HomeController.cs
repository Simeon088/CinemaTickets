using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace cinemaTickets.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Route("Home/StatusCode")]
        public IActionResult StatusCodePage(int code)
        {
            Response.StatusCode = code;
            return View(code == 404 ? "NotFound" : "StatusCode", code);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("Request failed: {RequestId}", HttpContext.TraceIdentifier);
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
