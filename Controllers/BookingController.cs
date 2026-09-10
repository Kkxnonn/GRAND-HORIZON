using Microsoft.AspNetCore.Mvc;

namespace Suphitchaya_0301_L3.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult MyBookings()
        {
            return View();
        }
    }
}