using System.Collections.Generic;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class MyBookingsViewModel
    {
        public bool IsLoggedIn { get; set; } = false;
        public User? CurrentUser { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
