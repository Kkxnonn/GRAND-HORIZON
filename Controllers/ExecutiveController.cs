using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class ExecutiveController : Controller
    {
        private readonly Csi402dbContext _context;

        public ExecutiveController(Csi402dbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalRooms = await _context.Rooms.CountAsync();
            var occupiedRooms = await _context.Rooms.CountAsync(r => r.Status == "ไม่ว่าง (มีผู้เข้าพัก)");
            var availableRooms = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน");

            var totalRevenue = await _context.Payments
                .Where(p => p.Status == "อนุมัติ")
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var totalBookings = await _context.Bookings.CountAsync();

            var occupancyRate = totalRooms > 0 ? ((double)occupiedRooms / totalRooms) * 100 : 0;
            var adr = totalBookings > 0 ? (totalRevenue / totalBookings) : 0m;

            // Monthly reports
            var monthlyReports = await _context.MonthlyReports
                .OrderByDescending(m => m.Year)
                .ThenByDescending(m => m.Month)
                .Take(6)
                .ToListAsync();

            // Room type breakdown
            var roomTypes = await _context.RoomTypes
                .Include(rt => rt.Rooms)
                .Include(rt => rt.Bookings)
                .ToListAsync();

            var roomTypeSummaries = roomTypes.Select(rt => new RoomTypeRevenueSummary
            {
                RoomTypeName = rt.Name,
                PricePerNight = rt.BasePrice,
                TotalRooms = rt.Rooms.Count,
                TotalBookings = rt.Bookings.Count,
                TotalRevenue = rt.Bookings.Where(b => b.Status == "ยืนยันแล้ว" || b.Status == "เข้าพักเรียบร้อยแล้ว").Sum(b => b.TotalAmount)
            }).ToList();

            var recentBookings = await _context.Bookings
                .Include(b => b.RoomType)
                .Include(b => b.Room)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            var viewModel = new ExecutiveViewModel
            {
                TotalRevenue = totalRevenue,
                MonthlyRevenue = monthlyReports.FirstOrDefault()?.TotalRevenue ?? (totalRevenue * 0.45m),
                TotalBookings = totalBookings,
                TotalRooms = totalRooms,
                OccupiedRooms = occupiedRooms,
                AvailableRooms = availableRooms,
                OccupancyRate = Math.Round(occupancyRate, 1),
                AverageDailyRate = Math.Round(adr, 2),
                MonthlyReports = monthlyReports,
                RoomTypeSummaries = roomTypeSummaries,
                RecentBookings = recentBookings
            };

            return View(viewModel);
        }
    }
}
