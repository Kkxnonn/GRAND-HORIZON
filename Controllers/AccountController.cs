using Microsoft.AspNetCore.Mvc;

namespace Suphitchaya_0301_L3.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}