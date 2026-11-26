using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class BookingController : Controller
    {
        private readonly Csi402dbContext _context;

        public BookingController(Csi402dbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> MyBookings()
        {
            var viewModel = new MyBookingsViewModel();

            var isLoggedIn = HttpContext.Session.GetString("IsLoggedIn") == "true";
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (isLoggedIn && !string.IsNullOrEmpty(userEmail))
            {
                viewModel.IsLoggedIn = true;
                viewModel.CurrentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

                if (viewModel.CurrentUser != null)
                {
                    viewModel.Bookings = await _context.Bookings
                        .Include(b => b.RoomType)
                        .Include(b => b.Room)
                        .Include(b => b.Payments)
                        .Where(b => b.UserId == viewModel.CurrentUser.Id || b.GuestEmail == userEmail)
                        .OrderByDescending(b => b.CreatedAt)
                        .ToListAsync();
                }
            }
            else
            {
                viewModel.IsLoggedIn = false;
                viewModel.CurrentUser = null;
                viewModel.Bookings = new List<Booking>();
            }

            return View(viewModel);
        }

        // GET: Booking/Create
        [HttpGet]
        public async Task<IActionResult> Create(int? roomTypeId, string? roomName, DateTime? checkIn, DateTime? checkOut, int? guests)
        {
            var roomTypes = await _context.RoomTypes.Where(rt => rt.Status == "เปิดขาย").ToListAsync();
            RoomType? selectedType = null;

            if (roomTypeId.HasValue)
            {
                selectedType = roomTypes.FirstOrDefault(rt => rt.Id == roomTypeId.Value);
            }
            else if (!string.IsNullOrEmpty(roomName))
            {
                selectedType = roomTypes.FirstOrDefault(rt => 
                    rt.Name.ToLower().Contains(roomName.ToLower()) || 
                    roomName.ToLower().Contains(rt.Name.ToLower()));
            }

            selectedType ??= roomTypes.FirstOrDefault();

            // กำหนดวันเช็กอินและเช็กเอาต์ (ราคาเหมือนกันทุกวัน คำนวณตามจำนวนคืน)
            DateTime inDate = checkIn.HasValue && checkIn.Value.Date >= DateTime.Today 
                ? checkIn.Value.Date 
                : DateTime.Today;

            DateTime outDate = checkOut.HasValue && checkOut.Value.Date > inDate 
                ? checkOut.Value.Date 
                : inDate.AddDays(1);

            int guestCount = guests.HasValue && guests.Value > 0 
                ? guests.Value 
                : (selectedType?.MaxGuests ?? 2);

            var model = new BookingCreateViewModel
            {
                AvailableRoomTypes = roomTypes,
                RoomTypeId = selectedType?.Id ?? 0,
                RoomTypeName = selectedType?.Name,
                RoomImageUrl = selectedType?.ImageUrl,
                RoomPricePerNight = selectedType?.BasePrice ?? 2800m,
                CheckInDate = inDate,
                CheckOutDate = outDate,
                NumberOfGuests = guestCount
            };

            // ดึงข้อมูลผู้ใช้จาก Session เพื่อเติมในฟอร์มล่วงหน้า
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (!string.IsNullOrEmpty(userEmail))
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                if (user != null)
                {
                    model.GuestName = user.FullName;
                    model.GuestEmail = user.Email;
                    model.GuestPhone = user.Phone ?? "";
                }
            }

            // รายชื่อห้องว่างสำหรับประเภทห้องนี้
            if (selectedType != null)
            {
                model.AvailableRooms = await _context.Rooms
                    .Where(r => r.RoomTypeId == selectedType.Id && r.Status == "พร้อมใช้งาน")
                    .OrderBy(r => r.RoomNumber)
                    .ToListAsync();
            }

            return View(model);
        }

        // POST: Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            var roomType = await _context.RoomTypes.FindAsync(model.RoomTypeId);
            if (roomType == null)
            {
                ModelState.AddModelError("RoomTypeId", "ไม่พบประเภทห้องพักที่เลือก");
            }

            if (model.CheckInDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("CheckInDate", "วันที่เช็กอินต้องไม่เป็นวันที่ผ่านมาแล้ว");
            }

            if (model.CheckOutDate.Date <= model.CheckInDate.Date)
            {
                ModelState.AddModelError("CheckOutDate", "วันที่เช็กเอาต์ต้องอยู่หลังวันที่เช็กอินอย่างน้อย 1 คืน");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableRoomTypes = await _context.RoomTypes.Where(rt => rt.Status == "เปิดขาย").ToListAsync();
                model.AvailableRooms = await _context.Rooms
                    .Where(r => r.RoomTypeId == model.RoomTypeId && r.Status == "พร้อมใช้งาน")
                    .OrderBy(r => r.RoomNumber)
                    .ToListAsync();
                return View(model);
            }

            var nights = (model.CheckOutDate.Date - model.CheckInDate.Date).Days;
            if (nights < 1) nights = 1;

            var pricePerNight = roomType!.BasePrice;
            var breakfastFee = model.BreakfastIncluded ? (350m * model.NumberOfGuests * nights) : 0m;
            var totalAmount = (pricePerNight * nights) + breakfastFee;

            // 1. ค้นหาห้องว่างพร้อมใช้งาน
            Room? assignedRoom = null;
            if (model.SelectedRoomId.HasValue)
            {
                assignedRoom = await _context.Rooms
                    .FirstOrDefaultAsync(r => r.Id == model.SelectedRoomId.Value && r.Status == "พร้อมใช้งาน");
            }

            assignedRoom ??= await _context.Rooms
                .FirstOrDefaultAsync(r => r.RoomTypeId == model.RoomTypeId && r.Status == "พร้อมใช้งาน");

            // ดึง UserId จาก Session ถ้าเข้าสู่ระบบอยู่
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                var userEmail = HttpContext.Session.GetString("UserEmail");
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                    userId = user?.Id;
                }
            }

            // 2. สร้างและบันทึก Booking พร้อมวันเวลาที่จอง (CreatedAt)
            var bookingCode = $"#GH-{DateTime.Now.Year}-{Random.Shared.Next(1000, 9999)}";
            var booking = new Booking
            {
                BookingCode = bookingCode,
                UserId = userId,
                RoomTypeId = model.RoomTypeId,
                RoomId = assignedRoom?.Id,
                GuestName = model.GuestName.Trim(),
                GuestEmail = model.GuestEmail.Trim().ToLower(),
                GuestPhone = model.GuestPhone.Trim(),
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate,
                NumberOfNights = nights,
                NumberOfGuests = model.NumberOfGuests,
                BreakfastIncluded = model.BreakfastIncluded,
                SpecialRequests = model.SpecialRequests?.Trim(),
                TotalAmount = totalAmount,
                Status = "ยืนยันแล้ว", // เมื่อมีการบันทึกการชำระเงินเรียบร้อย
                CreatedAt = DateTime.UtcNow, // บันทึกวันเวลาที่ทำการจอง
                UpdatedAt = DateTime.UtcNow
            };

            // 3. ปรับเปลี่ยนสถานะห้องพักในระบบจัดการห้องพัก (RoomManagement) เป็น "ไม่ว่าง (มีผู้เข้าพัก)"
            if (assignedRoom != null)
            {
                assignedRoom.Status = "ไม่ว่าง (มีผู้เข้าพัก)";
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync(); // บันทึกเพื่อให้ได้ booking.Id

            // 4. สร้างและบันทึก Payment พร้อมวันเวลาการชำระเงิน และสถานะ Payment
            var paymentCode = $"#PAY-{Random.Shared.Next(100, 999)}";
            var payment = new Payment
            {
                PaymentCode = paymentCode,
                BookingId = booking.Id,
                PayerName = model.GuestName.Trim(),
                Amount = totalAmount,
                PaymentMethod = model.PaymentMethod,
                Status = "อนุมัติ", // บันทึกสถานะการชำระเงิน
                PaymentDate = DateTime.UtcNow, // บันทึกวันเวลาที่ชำระเงิน
                ApprovedAt = DateTime.UtcNow,
                Notes = $"ชำระเงินจองห้องพัก {roomType.Name} ผ่าน {model.PaymentMethod} เรียบร้อยแล้ว"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"จองห้องพักและบันทึกการชำระเงินสำเร็จ! รหัสการจอง: {booking.BookingCode} (ห้อง {assignedRoom?.RoomNumber ?? "จัดสรรอัตโนมัติ"})";
            return RedirectToAction(nameof(Confirmation), new { id = booking.Id });
        }

        // ==========================================
        // BOOKING CONFIRMATION & VOUCHER (ใบยืนยันการจอง)
        // ==========================================

        // GET: Booking/Confirmation/5
        [HttpGet]
        public async Task<IActionResult> Confirmation(int? id, string? code)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var isLoggedIn = HttpContext.Session.GetString("IsLoggedIn") == "true";

            IQueryable<Booking> query = _context.Bookings
                .Include(b => b.RoomType)
                .Include(b => b.Room)
                .Include(b => b.Payments)
                .Include(b => b.User);

            Booking? booking = null;

            if (id.HasValue && id.Value > 0)
            {
                booking = await query.FirstOrDefaultAsync(b => b.Id == id.Value);
            }
            else if (!string.IsNullOrEmpty(code))
            {
                booking = await query.FirstOrDefaultAsync(b => b.BookingCode == code.Trim());
            }
            else if (isLoggedIn && !string.IsNullOrEmpty(userEmail))
            {
                booking = await query
                    .Where(b => b.GuestEmail == userEmail || (b.User != null && b.User.Email == userEmail))
                    .OrderByDescending(b => b.CreatedAt)
                    .FirstOrDefaultAsync();
            }

            if (booking == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข้อมูลใบยืนยันการจองที่ต้องการ";
                return RedirectToAction(nameof(MyBookings));
            }

            return View(booking);
        }

        // GET: Booking/Voucher/5
        [HttpGet]
        public Task<IActionResult> Voucher(int? id, string? code) => Confirmation(id, code);
    }
}
