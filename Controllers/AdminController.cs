using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class AdminController : Controller
    {
        private readonly Csi402dbContext _context;

        public AdminController(Csi402dbContext context)
        {
            _context = context;
        }

        private string? GetCurrentRole() => HttpContext.Session.GetString("UserRole") ?? "Admin";
        private bool IsAdmin() => string.Equals(GetCurrentRole(), "Admin", StringComparison.OrdinalIgnoreCase);
        private bool IsExecutive() => string.Equals(GetCurrentRole(), "Executive", StringComparison.OrdinalIgnoreCase);
        private bool IsManager() => string.Equals(GetCurrentRole(), "Manager", StringComparison.OrdinalIgnoreCase);
        private bool IsFrontDesk() => string.Equals(GetCurrentRole(), "FrontDesk", StringComparison.OrdinalIgnoreCase);
        private bool IsHousekeeping() => string.Equals(GetCurrentRole(), "Housekeeping", StringComparison.OrdinalIgnoreCase);
        private bool IsFinance() => string.Equals(GetCurrentRole(), "Finance", StringComparison.OrdinalIgnoreCase) || 
                                    string.Equals(GetCurrentRole(), "Financials", StringComparison.OrdinalIgnoreCase);

        // GET: Admin/Index (Dashboard)
        public async Task<IActionResult> Index()
        {
            var role = GetCurrentRole();
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Admin" });
            }

            // หากเป็นฝ่ายการเงิน (Finance) ให้พุ่งตรงไปที่หน้าระบบการเงินทันที
            if (IsFinance())
            {
                return RedirectToAction(nameof(PaymentList));
            }

            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var viewModel = new AdminDashboardViewModel
            {
                TotalBookingsCount = await _context.Bookings.CountAsync(),
                AvailableRoomsCount = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน"),
                TotalRoomsCount = await _context.Rooms.CountAsync(),
                TotalUsersCount = await _context.Users.CountAsync(),
                MonthlyRevenue = await _context.MonthlyReports
                    .OrderByDescending(r => r.Year).ThenByDescending(r => r.Month)
                    .Select(r => r.TotalRevenue)
                    .FirstOrDefaultAsync(),
                RecentBookings = await _context.Bookings
                    .Include(b => b.RoomType)
                    .Include(b => b.Room)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // GET: Admin/BookingList
        public async Task<IActionResult> BookingList()
        {
            var role = GetCurrentRole();
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Admin/BookingList" });
            }

            if (!IsAdmin() && !IsExecutive() && !IsManager() && !IsFrontDesk() && !IsFinance())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้";
                return RedirectToAction("Login", "Account");
            }

            var bookings = await _context.Bookings
                .Include(b => b.RoomType)
                .Include(b => b.Room)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // GET: Admin/RoomManagement
        public async Task<IActionResult> RoomManagement()
        {
            var role = GetCurrentRole();
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Admin/RoomManagement" });
            }

            if (!IsAdmin() && !IsManager() && !IsFrontDesk() && !IsHousekeeping())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้";
                return RedirectToAction("Login", "Account");
            }

            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            return View(rooms);
        }

        // GET: Admin/UserList
        public async Task<IActionResult> UserList()
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            var users = await _context.Users
                .OrderBy(u => u.Id)
                .ToListAsync();

            return View(users);
        }

        // GET: Admin/AddUser
        [HttpGet]
        public IActionResult AddUser()
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            return View(new User());
        }

        // POST: Admin/AddUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(User user)
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            if (ModelState.IsValid)
            {
                user.CreatedAt = DateTime.UtcNow;
                if (string.IsNullOrEmpty(user.Password))
                {
                    user.Password = "123456";
                }
                if (string.IsNullOrEmpty(user.Status))
                {
                    user.Status = "Active";
                }
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "เพิ่มผู้ใช้งานใหม่เรียบร้อยแล้ว";
                return RedirectToAction(nameof(UserList));
            }
            return View(user);
        }

        // GET: Admin/EditUser/5
        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข้อมูลผู้ใช้งานที่ต้องการแก้ไข";
                return RedirectToAction(nameof(UserList));
            }

            return View(user);
        }

        // POST: Admin/EditUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, User model)
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข้อมูลผู้ใช้งาน";
                return RedirectToAction(nameof(UserList));
            }

            if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email))
            {
                TempData["ErrorMessage"] = "กรุณากรอกชื่อและอีเมลให้ครบถ้วน";
                return View(model);
            }

            existingUser.FullName = model.FullName;
            existingUser.Email = model.Email;
            existingUser.Role = model.Role;
            existingUser.Department = model.Department;
            existingUser.Phone = model.Phone;
            existingUser.Status = model.Status;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                existingUser.Password = model.Password;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"แก้ไขข้อมูลผู้ใช้งาน {existingUser.FullName} เรียบร้อยแล้ว";
            return RedirectToAction(nameof(UserList));
        }

        // POST: Admin/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์ดำเนินการนี้ (เฉพาะผู้ดูแลระบบ Admin เท่านั้น)";
                return RedirectToAction(nameof(PaymentList));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "ไม่พบข้อมูลผู้ใช้งานที่ต้องการลบ";
                return RedirectToAction(nameof(UserList));
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"ลบผู้ใช้งาน {user.FullName} เรียบร้อยแล้ว";
            return RedirectToAction(nameof(UserList));
        }

        // GET: Admin/PaymentList
        public async Task<IActionResult> PaymentList()
        {
            var role = GetCurrentRole();
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Admin/PaymentList" });
            }

            var payments = await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Room)
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.RoomType)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        // POST: Admin/UpdatePaymentStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePaymentStatus(int paymentId, string status)
        {
            var role = GetCurrentRole();
            if (!IsAdmin() && !IsFinance() && !IsExecutive())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์ดำเนินการนี้";
                return RedirectToAction("Login", "Account");
            }

            var payment = await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b!.Room)
                .FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment == null)
            {
                TempData["ErrorMessage"] = "ไม่พบรายการชำระเงินที่ต้องการอัปเดต";
                return RedirectToAction(nameof(PaymentList));
            }

            payment.Status = status;

            if (status == "อนุมัติ")
            {
                payment.ApprovedAt = DateTime.UtcNow;

                if (payment.Booking != null)
                {
                    payment.Booking.Status = "ยืนยันแล้ว";
                    payment.Booking.UpdatedAt = DateTime.UtcNow;

                    // ปรับสถานะห้องพักในระบบจัดการห้องพัก (RoomManagement) เป็น "ไม่ว่าง (มีผู้เข้าพัก)"
                    if (payment.Booking.Room != null)
                    {
                        payment.Booking.Room.Status = "ไม่ว่าง (มีผู้เข้าพัก)";
                    }
                }

                TempData["SuccessMessage"] = $"อนุมัติการชำระเงิน {payment.PaymentCode} และยืนยันสถานะการจองสำเร็จ";
            }
            else if (status == "ปฏิเสธ")
            {
                payment.ApprovedAt = null;

                if (payment.Booking != null)
                {
                    payment.Booking.Status = "รอชำระเงิน";
                    payment.Booking.UpdatedAt = DateTime.UtcNow;

                    // คืนสถานะห้องพักกลับเป็น "พร้อมใช้งาน"
                    if (payment.Booking.Room != null && payment.Booking.Room.Status == "ไม่ว่าง (มีผู้เข้าพัก)")
                    {
                        payment.Booking.Room.Status = "พร้อมใช้งาน";
                    }
                }

                TempData["SuccessMessage"] = $"ปฏิเสธการชำระเงิน {payment.PaymentCode} เรียบร้อยแล้ว";
            }
            else
            {
                payment.ApprovedAt = null;
                TempData["SuccessMessage"] = $"ปรับสถานะการชำระเงิน {payment.PaymentCode} เป็น '{status}' สำเร็จ";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(PaymentList));
        }

        // POST: Admin/UpdateRoomStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRoomStatus(int roomId, string status)
        {
            if (!IsAdmin() && !IsManager() && !IsFrontDesk() && !IsHousekeeping())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์แก้ไขสถานะห้องพัก";
                return RedirectToAction(nameof(RoomManagement));
            }

            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null)
            {
                TempData["ErrorMessage"] = "ไม่พบห้องพักที่ต้องการอัปเดต";
                return RedirectToAction(nameof(RoomManagement));
            }

            room.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"อัปเดตสถานะห้อง {room.RoomNumber} เป็น '{status}' สำเร็จ";
            return RedirectToAction(nameof(RoomManagement));
        }

        // POST: Admin/UpdateBookingStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status)
        {
            if (!IsAdmin() && !IsManager() && !IsFrontDesk())
            {
                TempData["ErrorMessage"] = "คุณไม่มีสิทธิ์แก้ไขสถานะการจอง";
                return RedirectToAction(nameof(BookingList));
            }

            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
            {
                TempData["ErrorMessage"] = "ไม่พบรายการจองห้องพัก";
                return RedirectToAction(nameof(BookingList));
            }

            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;

            // ซิงค์สถานะห้องพักตามสถานะการจอง
            if (booking.Room != null)
            {
                if (status == "เข้าพักเรียบร้อยแล้ว" || status == "ยืนยันแล้ว")
                {
                    booking.Room.Status = "ไม่ว่าง (มีผู้เข้าพัก)";
                }
                else if (status == "ยกเลิก")
                {
                    booking.Room.Status = "พร้อมใช้งาน";
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"อัปเดตสถานะการจอง {booking.BookingCode} เป็น '{status}' เรียบร้อยแล้ว";
            return RedirectToAction(nameof(BookingList));
        }

        // GET: Admin/Reports
        public async Task<IActionResult> Reports()
        {
            var role = GetCurrentRole();
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Admin/Reports" });
            }

            var reports = await _context.MonthlyReports
                .OrderByDescending(r => r.Year)
                .ThenByDescending(r => r.Month)
                .ToListAsync();

            return View(reports);
        }
    }
}