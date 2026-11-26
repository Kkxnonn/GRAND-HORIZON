using System.Collections.Generic;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class AdminDashboardViewModel
    {
        public int TotalBookingsCount { get; set; }
        public int AvailableRoomsCount { get; set; }
        public int TotalRoomsCount { get; set; }
        public int TotalUsersCount { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<Booking> RecentBookings { get; set; } = new List<Booking>();
    }
}
