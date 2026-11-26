using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Suphitchaya_0301_L3.Models;
using Suphitchaya_0301_L3.Viewmodels;

namespace Suphitchaya_0301_L3.Controllers
{
    public class AccountController : Controller
    {
        private readonly Csi402dbContext _context;

        public AccountController(Csi402dbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LOGIN
        // ==========================================

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            // ถ้าล็อกอินอยู่แล้วให้พาไปหน้า MyBookings หรือ returnUrl
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("MyBookings", "Booking");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. ตรวจสอบในฐานข้อมูล MySQL
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

            if (user != null)
            {
                if (user.Status != "Active")
                {
                    ViewBag.Error = "บัญชีนี้ถูกระงับการใช้งาน กรุณาติดต่อผู้ดูแลระบบ";
                    return View(model);
                }

                // บันทึกสถานะและข้อมูลลงใน Session
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetInt32("UserId", user.Id);

                // คัดแยกหน้าเริ่มต้นตามบทบาท (Role Routing)
                if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Admin");
                }

                if (user.Role.Equals("Executive", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Executive");
                }

                if (user.Role.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Manager");
                }

                if (user.Role.Equals("FrontDesk", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "FrontDesk");
                }

                if (user.Role.Equals("Housekeeping", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Housekeeping");
                }

                if (user.Role.Equals("Finance", StringComparison.OrdinalIgnoreCase) || 
                    user.Role.Equals("Financials", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("PaymentList", "Admin");
                }

                // หากมี returnUrl ให้ redirect กลับไปที่หน้านั้น
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("MyBookings", "Booking");
            }

            // 2. Fallback บัญชีผู้ดูแลระบบ (Admin)
            if (model.Email.Equals("admin@grandhorizon.com", StringComparison.OrdinalIgnoreCase) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "ผู้ดูแลระบบ (System Administrator)");
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Index", "Admin");
            }

            // 3. Fallback บัญชีเจ้าของกิจการ (Executive) 
            if (model.Email.Equals("executive@grandhorizon.com", StringComparison.OrdinalIgnoreCase) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "คุณพิธาน พิริยะกุล (Executive Director)");
                HttpContext.Session.SetString("UserRole", "Executive");
                return RedirectToAction("Index", "Executive");
            }

            // 4. Fallback บัญชีผู้จัดการโรงแรม (Manager)
            if ((model.Email.Equals("manager@grandhorizon.com", StringComparison.OrdinalIgnoreCase) || 
                 model.Email.Equals("somchai@example.com", StringComparison.OrdinalIgnoreCase)) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "คุณสมชาย ใจดี (Hotel Manager)");
                HttpContext.Session.SetString("UserRole", "Manager");
                return RedirectToAction("Index", "Manager");
            }

            // 5. Fallback บัญชีพนักงานต้อนรับ (Front Desk)
            if ((model.Email.Equals("frontdesk@grandhorizon.com", StringComparison.OrdinalIgnoreCase) || 
                 model.Email.Equals("wilai@example.com", StringComparison.OrdinalIgnoreCase)) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "คุณวิไล สุขสำราญ (Front Desk)");
                HttpContext.Session.SetString("UserRole", "FrontDesk");
                return RedirectToAction("Index", "FrontDesk");
            }

            // 6. Fallback บัญชีแผนกแม่บ้าน (Housekeeping)
            if (model.Email.Equals("housekeeping@grandhorizon.com", StringComparison.OrdinalIgnoreCase) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "คุณสุดา ปัดกวาด (หัวหน้าแผนกแม่บ้าน)");
                HttpContext.Session.SetString("UserRole", "Housekeeping");
                return RedirectToAction("Index", "Housekeeping");
            }

            // 7. Fallback บัญชีการเงิน (Finance)
            if (model.Email.Equals("finance@grandhorizon.com", StringComparison.OrdinalIgnoreCase) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "เจ้าหน้าที่ฝ่ายการเงิน (Finance Officer)");
                HttpContext.Session.SetString("UserRole", "Finance");
                return RedirectToAction("PaymentList", "Admin");
            }

            // 8. Fallback บัญชีสมาชิกทั่วไป (Member)
            if (model.Email.Equals("member@example.com", StringComparison.OrdinalIgnoreCase) && model.Password == "123456")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", "คุณสุพิชฌาย์ สุขใจ");
                HttpContext.Session.SetString("UserRole", "Member");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("MyBookings", "Booking");
            }

            // ถ้าล็อกอินไม่ผ่าน
            ViewBag.Error = "อีเมลหรือรหัสผ่านไม่ถูกต้อง กรุณาตรวจสอบและลองใหม่อีกครั้ง";
            return View(model);
        }

        // ==========================================
        // REGISTER
        // ==========================================

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                return RedirectToAction("MyBookings", "Booking");
            }

            return View(new RegisterViewModel());
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. ตรวจสอบว่ามีอีเมลนี้ในระบบแล้วหรือไม่
            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (emailExists)
            {
                ModelState.AddModelError("Email", "อีเมลนี้มีผู้ใช้งานในระบบแล้ว กรุณาใช้อีเมลอื่น หรือเข้าสู่ระบบ");
                return View(model);
            }

            // 2. สร้าง Entity User ใหม่และบันทึกลง MySQL
            var username = model.Email.Contains('@') ? model.Email.Split('@')[0] : model.Email;
            var newUser = new User
            {
                Username = username,
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLower(),
                Phone = model.Phone?.Trim(),
                Password = model.Password, // ในระบบจริงสามารถเข้ารหัส Hash เพิ่มเติมได้
                Role = "Member",
                Department = "Customer",
                Status = "Active",
                MembershipTier = "Silver",
                RewardPoints = 0,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // 3. เข้าสู่ระบบอัตโนมัติให้ผู้ใช้ทันทีหลังสมัครสมาชิก
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("UserEmail", newUser.Email);
            HttpContext.Session.SetString("UserName", newUser.FullName);
            HttpContext.Session.SetString("UserRole", newUser.Role);
            HttpContext.Session.SetInt32("UserId", newUser.Id);

            // แสดงผลหน้าแจ้งเตือนการสมัครสมาชิกสำเร็จ
            return View("RegisterResult", model);
        }

        // ==========================================
        // PROFILE (ข้อมูลส่วนตัว)
        // ==========================================

        // GET: Account/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Account/Profile" });
            }

            var userEmail = HttpContext.Session.GetString("UserEmail");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                var fallbackName = HttpContext.Session.GetString("UserName") ?? "คุณสุพิชฌาย์";
                var fallbackRole = HttpContext.Session.GetString("UserRole") ?? "Member";
                var fallbackModel = new UserProfileViewModel
                {
                    FullName = fallbackName,
                    Email = userEmail ?? "member@example.com",
                    Username = (userEmail ?? "member").Split('@')[0],
                    Role = fallbackRole,
                    MembershipTier = "Silver",
                    RewardPoints = 1250,
                    CreatedAt = DateTime.UtcNow.AddMonths(-3),
                    TotalBookings = 0
                };
                return View(fallbackModel);
            }

            var totalBookings = await _context.Bookings.CountAsync(b => b.UserId == user.Id || b.GuestEmail == user.Email);

            var model = new UserProfileViewModel
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                Department = user.Department,
                MembershipTier = user.MembershipTier ?? "Silver",
                RewardPoints = user.RewardPoints,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                TotalBookings = totalBookings
            };

            return View(model);
        }

        // POST: Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UserProfileViewModel model)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Account/Profile" });
            }

            var userEmail = HttpContext.Session.GetString("UserEmail");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail || (model.Id > 0 && u.Id == model.Id));

            if (user != null)
            {
                if (!string.IsNullOrWhiteSpace(model.FullName))
                {
                    user.FullName = model.FullName.Trim();
                }
                user.Phone = model.Phone?.Trim();

                if (!string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    if (model.NewPassword != model.ConfirmNewPassword)
                    {
                        ModelState.AddModelError("ConfirmNewPassword", "รหัสผ่านใหม่และการยืนยันรหัสผ่านไม่ตรงกัน");
                        return View(model);
                    }
                    user.Password = model.NewPassword;
                }

                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                HttpContext.Session.SetString("UserName", user.FullName);
                TempData["SuccessMessage"] = "บันทึกและปรับปรุงข้อมูลส่วนตัวเรียบร้อยแล้ว";
                return RedirectToAction(nameof(Profile));
            }

            if (!string.IsNullOrWhiteSpace(model.FullName))
            {
                HttpContext.Session.SetString("UserName", model.FullName.Trim());
            }
            TempData["SuccessMessage"] = "บันทึกและปรับปรุงข้อมูลส่วนตัวเรียบร้อยแล้ว";
            return RedirectToAction(nameof(Profile));
        }

        // ==========================================
        // LOGOUT
        // ==========================================

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
