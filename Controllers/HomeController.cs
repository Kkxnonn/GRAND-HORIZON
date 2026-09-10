using Microsoft.AspNetCore.Mvc;

namespace Suphitchaya_0301_L3.Controllers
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

        public IActionResult Lab2()
        {
            return View();
        }

        public IActionResult Promotions()
        {
            return View();
        }

        // เพิ่ม Action สำหรับหน้า Rooms
        public IActionResult Rooms()
        {
            return View();
        }
    }
}