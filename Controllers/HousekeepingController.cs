using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Controllers
{
    public class HousekeepingController : Controller
    {
        private readonly Csi402dbContext _context;

        public HousekeepingController(Csi402dbContext context)
        {
            _context = context;
        }

        // GET: Housekeeping/Index
        public async Task<IActionResult> Index(int? floor, string? status)
        {
            var query = _context.Rooms.Include(r => r.RoomType).AsQueryable();

            if (floor.HasValue && floor.Value > 0)
            {
                query = query.Where(r => r.Floor == floor.Value);
            }

            if (!string.IsNullOrEmpty(status) && status != "ทั้งหมด")
            {
                query = query.Where(r => r.Status == status);
            }

            var rooms = await query.OrderBy(r => r.Floor).ThenBy(r => r.RoomNumber).ToListAsync();

            ViewBag.TotalRooms = await _context.Rooms.CountAsync();
            ViewBag.ReadyCount = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน");
            ViewBag.CleaningCount = await _context.Rooms.CountAsync(r => r.Status == "ทำความสะอาด" || r.Status.Contains("รอ"));
            ViewBag.OccupiedCount = await _context.Rooms.CountAsync(r => r.Status == "ไม่ว่าง (มีผู้เข้าพัก)");
            ViewBag.MaintenanceCount = await _context.Rooms.CountAsync(r => r.Status.Contains("ซ่อม") || r.Status.Contains("ปิด"));
            ViewBag.CurrentFloor = floor;
            ViewBag.CurrentStatus = status ?? "ทั้งหมด";

            return View(rooms);
        }

        // POST: Housekeeping/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int roomId, string status)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room != null)
            {
                room.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"อัปเดตสถานะห้อง {room.RoomNumber} เป็น \"{status}\" สำเร็จแล้ว";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
