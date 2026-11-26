using System.Collections.Generic;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class FrontDeskViewModel
    {
        public int CheckInTodayCount { get; set; }
        public int AvailableRoomsCount { get; set; }
        public List<Room> Rooms { get; set; } = new List<Room>();
    }
}
