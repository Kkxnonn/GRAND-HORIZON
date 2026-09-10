using Microsoft.AspNetCore.Mvc;

namespace Suphitchaya_0301_L3.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}