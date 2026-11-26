using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class FrontDeskController : Controller
    {
        private readonly Csi402dbContext _context;

        public FrontDeskController(Csi402dbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new FrontDeskViewModel
            {
                CheckInTodayCount = await _context.Bookings.CountAsync(b => b.Status == "ยืนยันแล้ว"),
                AvailableRoomsCount = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน"),
                Rooms = await _context.Rooms
                    .Include(r => r.RoomType)
                    .OrderBy(r => r.Floor)
                    .ThenBy(r => r.RoomNumber)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}
