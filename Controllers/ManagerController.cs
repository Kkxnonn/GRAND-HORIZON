using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Controllers
{
    public class ManagerController : Controller
    {
        private readonly Csi402dbContext _context;

        public ManagerController(Csi402dbContext context)
        {
            _context = context;
        }

        // GET: Manager/Index (GM Overview Dashboard)
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalRooms = await _context.Rooms.CountAsync();
            ViewBag.AvailableRooms = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน");
            ViewBag.OccupiedRooms = await _context.Rooms.CountAsync(r => r.Status == "ไม่ว่าง (มีผู้เข้าพัก)");
            ViewBag.CleaningRooms = await _context.Rooms.CountAsync(r => r.Status.Contains("ทำความสะอาด") || r.Status.Contains("รอ"));
            ViewBag.TotalBookings = await _context.Bookings.CountAsync();
            ViewBag.ConfirmedBookings = await _context.Bookings.CountAsync(b => b.Status == "ยืนยันแล้ว");
            ViewBag.TotalRevenue = await _context.Payments.Where(p => p.Status == "อนุมัติ").SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var roomTypes = await _context.RoomTypes
                .Include(rt => rt.Rooms)
                .Include(rt => rt.Bookings)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();

            return View(roomTypes);
        }

        // GET: Manager/Room (จัดการประเภทห้องพักและราคา)
        public async Task<IActionResult> Room()
        {
            var roomTypes = await _context.RoomTypes
                .Include(rt => rt.Rooms)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();

            return View(roomTypes);
        }
    }
}
