using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using pmv_ads_2026_1_e2_proj_int_t2_missaomoedinha.Models;

namespace pmv_ads_2026_1_e2_proj_int_t2_missaomoedinha.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
