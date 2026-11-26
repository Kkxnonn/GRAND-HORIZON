
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class HomeController : Controller
    {
        private readonly Csi402dbContext _context;

        public HomeController(Csi402dbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var roomTypes = await _context.RoomTypes
                .Where(rt => rt.Status == "เปิดขาย")
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();

            return View(roomTypes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Lab2()
        {
            return View();
        }

        // รายการห้องพัก
        public IActionResult Rooms(DateTime? checkIn, DateTime? checkOut, int? guests)
        {
            DateTime inDate = checkIn.HasValue && checkIn.Value.Date >= DateTime.Today ? checkIn.Value.Date : DateTime.Today.AddDays(1);
            DateTime outDate = checkOut.HasValue && checkOut.Value.Date > inDate ? checkOut.Value.Date : inDate.AddDays(2);
            ViewBag.CheckIn = inDate.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = outDate.ToString("yyyy-MM-dd");
            ViewBag.Guests = guests ?? 2;
            return View();
        }

        // โปรโมชั่นและสิทธิพิเศษ
        public IActionResult Promotions()
        {
            return View();
        }

        // Lab 5
        public IActionResult Lab5(string Name, string Lastname)
        {
            var Data = new Lab5Viewmodel();

            Data.Name = Name;
            Data.Lastname = Lastname;
            Data.UserId = "Kanon";
            Data.Password = "12346789";
            Data.Address = "Nonthaburi";
            Data.Age = 21;
            Data.Hight = 161;
            Data.Weight = 61;

            return View(Data);
        }

        public IActionResult Lab5_2()
        {
            var data = new List<Lab5Viewmodel>
            {
                new Lab5Viewmodel
                {
                    Name = "a",
                    Lastname = "b"
                },
                new Lab5Viewmodel
                {
                    Name = "c",
                    Lastname = "d"
                }
            };

            return View(data);
        }

        public IActionResult Lab5_3()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Lab5_3(Lab5Viewmodel data)
        {
            string c = data.Name + " " + data.Lastname;

            ViewBag.Name = c;

            return RedirectToAction(
                "Lab5",
                "Home",
                new
                {
                    Name = data.Name,
                    Lastname = data.Lastname
                }
            );
        }

        // รายละเอียดห้องพัก
        public async Task<IActionResult> RoomDetails(string roomName, DateTime? checkIn, DateTime? checkOut)
        {
            DateTime inDate = checkIn.HasValue && checkIn.Value.Date >= DateTime.Today ? checkIn.Value.Date : DateTime.Today.AddDays(1);
            DateTime outDate = checkOut.HasValue && checkOut.Value.Date > inDate ? checkOut.Value.Date : inDate.AddDays(2);
            ViewBag.CheckIn = inDate.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = outDate.ToString("yyyy-MM-dd");
            ViewBag.Nights = (outDate - inDate).Days;

            var room = new RoomDetailsViewModel();

            var dbRoomType = await _context.RoomTypes.FirstOrDefaultAsync(rt => 
                rt.Name.ToLower() == (roomName ?? "").ToLower() ||
                rt.Name.ToLower().Contains((roomName ?? "").ToLower()) ||
                (roomName ?? "").ToLower().Contains(rt.Name.ToLower()));

            if (dbRoomType != null)
            {
                room.RoomName = dbRoomType.Name;
                room.Description = dbRoomType.Description ?? "ห้องพักวิวสวย ตกแต่งสไตล์โมเดิร์น พร้อมสิ่งอำนวยความสะดวกครบครัน";
                room.Price = dbRoomType.BasePrice;
                room.Size = "45 ตารางเมตร";
                room.Bed = dbRoomType.MaxGuests > 2 ? "1 King Bed + 1 Queen Bed" : "King Size Bed";
                room.Guests = dbRoomType.MaxGuests;
                room.View = dbRoomType.Name.Contains("Ocean") || dbRoomType.Name.Contains("Sea") ? "Sea View" : (dbRoomType.Name.Contains("Garden") ? "Garden View" : "Panoramic View");
                room.Status = "พร้อมให้บริการ";
                ViewBag.RoomImage = string.IsNullOrEmpty(dbRoomType.ImageUrl) 
                    ? "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=1200" 
                    : dbRoomType.ImageUrl;
            }
            else if (roomName == "Deluxe Sea View")
            {
                room.RoomName = "Deluxe Sea View";
                room.Description =
                    "ห้องพักวิวทะเล ตกแต่งสไตล์โมเดิร์น " +
                    "เหมาะสำหรับผู้เข้าพักที่ต้องการความสะดวกสบาย";

                room.Price = 2800;
                room.Size = "35 ตารางเมตร";
                room.Bed = "King Size Bed";
                room.Guests = 3;
                room.View = "Sea View";
                room.Status = "พร้อมให้บริการ";

                ViewBag.RoomImage =
                    "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=1200";
            }
            else if (roomName == "Family Room")
            {
                room.RoomName = "Family Room";
                room.Description =
                    "ห้องพักสำหรับครอบครัว พื้นที่กว้างขวาง " +
                    "เหมาะสำหรับการเข้าพักพร้อมครอบครัว";

                room.Price = 4200;
                room.Size = "50 ตารางเมตร";
                room.Bed = "1 King Bed + 2 Single Beds";
                room.Guests = 4;
                room.View = "Garden View";
                room.Status = "พร้อมให้บริการ";

                ViewBag.RoomImage =
                    "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=1200";
            }
            else if (roomName == "Grand Horizon Suite")
            {
                room.RoomName = "Grand Horizon Suite";
                room.Description =
                    "ห้องพัก Suite ระดับพรีเมียม " +
                    "มีพื้นที่นั่งเล่นแยกเป็นสัดส่วน " +
                    "พร้อมวิวพาโนรามาและสิ่งอำนวยความสะดวกระดับโรงแรม";

                room.Price = 6500;
                room.Size = "85 ตารางเมตร";
                room.Bed = "2 King Size Beds";
                room.Guests = 6;
                room.View = "Panoramic View";
                room.Status = "พร้อมให้บริการ";

                ViewBag.RoomImage =
                    "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=1200";
            }
            else
            {
                return NotFound();
            }

            return View(room);
        }

        // Booking
        public IActionResult Booking(int id)
        {
            string? loginStatus =
                HttpContext.Session.GetString("IsLoggedIn");

            if (loginStatus != "true")
            {
                return RedirectToAction(
                    "Login",
                    "Account",
                    new
                    {
                        returnUrl = Url.Action(
                            "Booking",
                            "Home",
                            new { id = id }
                        )
                    }
                );
            }

            return View();
        }
    }
}
