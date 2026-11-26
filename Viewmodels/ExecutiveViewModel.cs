using System.Collections.Generic;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class ExecutiveViewModel
    {
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int TotalRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int AvailableRooms { get; set; }
        public double OccupancyRate { get; set; }
        public decimal AverageDailyRate { get; set; }
        public List<MonthlyReport> MonthlyReports { get; set; } = new();
        public List<RoomTypeRevenueSummary> RoomTypeSummaries { get; set; } = new();
        public List<Booking> RecentBookings { get; set; } = new();
    }

    public class RoomTypeRevenueSummary
    {
        public string RoomTypeName { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public int TotalRooms { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
