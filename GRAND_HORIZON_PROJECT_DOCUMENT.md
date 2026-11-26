

---

## ฟังก์ชันที่ 5: แคตตาล็อกห้องพักและตัวกรองข้อมูลราคา/ประเภท (Room Catalog & Filter)

### 5.1 ViewModel / Model ที่ใช้
ระบบใช้ Entity Model `RoomType` ร่วมกับ `ViewBag` ในการส่งข้อมูลตัวกรอง (Filters):

```csharp
namespace Suphitchaya_0301_L3.Models;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public string? Size { get; set; }
    public string? BedType { get; set; }
    public int MaxGuests { get; set; } = 2;
    public string? ViewType { get; set; }
    public int TotalRooms { get; set; } = 0;
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "เปิดขาย";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 5.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `HomeController`
- **ชื่อ Action:** `Rooms`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** `string? search`, `decimal? minPrice`, `decimal? maxPrice`, `string? roomType`, `int? guests`, `DateTime? checkIn`, `DateTime? checkOut`

### 5.3 Controller Action Code
```csharp
// GET: Home/Rooms
public async Task<IActionResult> Rooms(string? search, decimal? minPrice, decimal? maxPrice, string? roomType, int? guests, DateTime? checkIn, DateTime? checkOut)
{
    var query = _context.RoomTypes.Where(rt => rt.Status == "เปิดขาย").AsQueryable();

    // กรองตามคำค้นหาชื่อห้อง
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(rt => rt.Name.Contains(search) || (rt.Description != null && rt.Description.Contains(search)));
    }

    // กรองตามประเภทห้องพัก
    if (!string.IsNullOrWhiteSpace(roomType) && roomType != "all")
    {
        query = query.Where(rt => rt.Name.Contains(roomType));
    }

    // กรองตามช่วงราคาต่อคืน
    if (minPrice.HasValue)
    {
        query = query.Where(rt => rt.BasePrice >= minPrice.Value);
    }
    if (maxPrice.HasValue)
    {
        query = query.Where(rt => rt.BasePrice <= maxPrice.Value);
    }

    // กรองตามจำนวนผู้เข้าพักที่รองรับ
    if (guests.HasValue && guests.Value > 0)
    {
        query = query.Where(rt => rt.MaxGuests >= guests.Value);
    }

    ViewBag.Search = search;
    ViewBag.MinPrice = minPrice ?? 1000;
    ViewBag.MaxPrice = maxPrice ?? 10000;
    ViewBag.SelectedType = roomType;
    ViewBag.Guests = guests ?? 2;
    ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");
    ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd") ?? DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

    var rooms = await query.OrderBy(rt => rt.BasePrice).ToListAsync();
    return View(rooms);
}
```

### 5.4 ลำดับการทำงาน
1. ผู้ใช้เรียกหน้า `/Home/Rooms` หรือกดค้นหาจากหน้าแรก
2. Controller Action `Rooms` สร้าง `IQueryable<RoomType>` จากตาราง `room_types`
3. ทำการตรวจสอบเงื่อนไข Filter: คำค้นหา (search), ราคาต่ำสุด-สูงสุด (minPrice/maxPrice), ประเภทห้อง (roomType) และจำนวนแขก (guests)
4. ส่งผลลัพธ์รายการห้องพักที่ผ่านเงื่อนไขไปยัง View `Rooms.cshtml`
5. ผู้ใช้สามารถปรับเปลี่ยนแถบเลื่อนราคา (Price Range Slider) หรือเลือก Checkbox ประเภทห้องเพื่อกรองข้อมูลแบบไดนามิกได้ทันที

### 5.5 ตัวอย่าง View (Views/Home/Rooms.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.RoomType>
@{
    ViewData["Title"] = "ห้องพัก & ห้องชุด - GRAND HORIZON";
    Layout = "_HomeLayout";
}

<div class="container my-5">
    <div class="row">
        <!-- Sidebar ตัวกรองค้นหา -->
        <div class="col-lg-3 mb-4">
            <div class="card p-3 shadow-sm border-0 rounded-4">
                <h5 class="fw-bold mb-3"><i class="bi bi-funnel me-2 text-primary"></i>ค้นหาห้องพัก</h5>
                <form method="get" asp-action="Rooms">
                    <div class="mb-3">
                        <label class="form-label text-muted small">ชื่อห้องพัก</label>
                        <input type="text" name="search" class="form-control" value="@ViewBag.Search" placeholder="ค้นหาชื่อห้องพัก..." />
                    </div>
                    <div class="mb-3">
                        <label class="form-label text-muted small">ช่วงราคา (฿)</label>
                        <input type="range" class="form-range" min="1000" max="10000" step="500" id="priceRange" name="maxPrice" value="@ViewBag.MaxPrice" />
                        <div class="d-flex justify-content-between small text-secondary">
                            <span>฿1,000</span>
                            <span id="priceVal">฿@ViewBag.MaxPrice</span>
                        </div>
                    </div>
                    <button type="submit" class="btn btn-primary w-100 py-2"><i class="bi bi-search me-1"></i>กรองข้อมูล</button>
                    <a asp-action="Rooms" class="btn btn-light w-100 mt-2 text-secondary">ล้างตัวกรอง</a>
                </form>
            </div>
        </div>

        <!-- รายการห้องพัก -->
        <div class="col-lg-9">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h4 class="fw-bold mb-0">ห้องพักทั้งหมดของ Grand Horizon</h4>
                <span class="text-muted small">พบ @Model.Count() ประเภทห้องพัก</span>
            </div>

            @foreach (var room in Model)
            {
                <div class="card mb-4 border-0 shadow-sm rounded-4 overflow-hidden">
                    <div class="row g-0">
                        <div class="col-md-5">
                            <img src="@(room.ImageUrl ?? "/images/deluxe.jpg")" class="img-fluid h-100 w-100 object-fit-cover" alt="@room.Name" />
                        </div>
                        <div class="col-md-7 p-4 d-flex flex-column justify-content-between">
                            <div>
                                <h4 class="fw-bold text-dark">@room.Name</h4>
                                <p class="text-muted small mb-2">@room.Description</p>
                                <div class="d-flex flex-wrap gap-2 mb-3">
                                    <span class="badge bg-light text-dark"><i class="bi bi-people me-1"></i>สูงสุด @room.MaxGuests ท่าน</span>
                                    <span class="badge bg-light text-dark"><i class="bi bi-aspect-ratio me-1"></i>@room.Size</span>
                                    <span class="badge bg-light text-dark"><i class="bi bi-eye me-1"></i>@room.ViewType</span>
                                </div>
                            </div>
                            <div class="d-flex justify-content-between align-items-end pt-3 border-top">
                                <div>
                                    <span class="text-muted small">ราคาเริ่มต้น / คืน</span>
                                    <h3 class="fw-bold text-primary mb-0">฿@room.BasePrice.ToString("N0")</h3>
                                </div>
                                <div class="d-flex gap-2">
                                    <a asp-action="RoomDetails" asp-route-id="@room.Id" class="btn btn-outline-primary px-3">ดูรายละเอียด</a>
                                    <a asp-controller="Booking" asp-action="Create" asp-route-roomTypeId="@room.Id" class="btn btn-primary px-4">จองห้องพัก</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            }
        </div>
    </div>
</div>
```

### 5.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`room_types`:** ดำเนินการ **SELECT** กรองและจัดเรียงข้อมูลประเภทห้องพัก

### 5.7 Output ของระบบ
หน้าจอแสดงรายการห้องพักแบบ Responsive พร้อมแผงตัวกรองฝั่งซ้าย การ์ดห้องพักแนวนอนแสดงภาพ สิ่งอำนวยความสะดวก ป้ายราคามาตรฐาน และปุ่ม "จองห้องพัก" นำทางสู่ระบบการจองทันที

---

## ฟังก์ชันที่ 6: การแสดงรายละเอียดห้องพักและสิ่งอำนวยความสะดวก (Room Details)

### 6.1 ViewModel ที่ใช้
```csharp
namespace Suphitchaya_0301_L3.Viewmodels
{
    public class RoomDetailsViewModel
    {
        public string RoomName { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string Size { get; set; } = "";
        public string Bed { get; set; } = "";
        public int Guests { get; set; }
        public string View { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
```

### 6.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `HomeController`
- **ชื่อ Action:** `RoomDetails`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** `int id`

### 6.3 Controller Action Code
```csharp
// GET: Home/RoomDetails/5
public async Task<IActionResult> RoomDetails(int id)
{
    var roomType = await _context.RoomTypes
        .Include(rt => rt.Rooms)
        .FirstOrDefaultAsync(rt => rt.Id == id);

    if (roomType == null)
    {
        return NotFound();
    }

    var availableRooms = roomType.Rooms.Count(r => r.Status == "พร้อมใช้งาน");
    ViewBag.AvailableCount = availableRooms;

    return View(roomType);
}
```

### 6.4 ลำดับการทำงาน
1. ผู้ใช้คลิกปุ่ม "ดูรายละเอียด" ของห้องพักที่สนใจ
2. Controller Action `RoomDetails` รับพารามิเตอร์ `id` ของประเภทห้องพัก
3. คิวรีข้อมูลจาก `room_types` พร้อมนับจำนวนห้องในตาราง `rooms` ที่มีสถานะ `'พร้อมใช้งาน'`
4. ส่งข้อมูลไปยัง View `RoomDetails.cshtml` เพื่อแสดงรายละเอียดเตียง สิ่งอำนวยความสะดวก นโยบายการเข้าพัก และจำนวนห้องว่างปัจจุบัน

### 6.5 ตัวอย่าง View (Views/Home/RoomDetails.cshtml)
```html
@model Suphitchaya_0301_L3.Models.RoomType
@{
    ViewData["Title"] = Model.Name + " - รายละเอียดห้องพัก";
    Layout = "_HomeLayout";
}

<div class="container my-5">
    <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a asp-action="Index">หน้าแรก</a></li>
            <li class="breadcrumb-item"><a asp-action="Rooms">ห้องพัก & ห้องชุด</a></li>
            <li class="breadcrumb-item active">@Model.Name</li>
        </ol>
    </nav>

    <div class="row g-4">
        <div class="col-lg-8">
            <img src="@(Model.ImageUrl ?? "/images/deluxe.jpg")" class="img-fluid rounded-4 w-100 shadow-sm mb-4" alt="@Model.Name" />
            <h2 class="fw-bold">@Model.Name</h2>
            <p class="lead text-secondary">@Model.Description</p>

            <h5 class="fw-bold mt-4 mb-3">สิ่งอำนวยความสะดวกภายในห้องพัก</h5>
            <div class="row g-3">
                <div class="col-6 col-md-4"><i class="bi bi-wifi text-primary me-2"></i>Wi-Fi ความเร็วสูงฟรี</div>
                <div class="col-6 col-md-4"><i class="bi bi-tv text-primary me-2"></i>Smart TV 55 นิ้ว 4K</div>
                <div class="col-6 col-md-4"><i class="bi bi-cup-hot text-primary me-2"></i>เครื่องชงกาแฟแคปซูล</div>
                <div class="col-6 col-md-4"><i class="bi bi-safe text-primary me-2"></i>ตู้เซฟนิรภัยอิเล็กทรอนิกส์</div>
                <div class="col-6 col-md-4"><i class="bi bi-droplet text-primary me-2"></i>อ่างอาบน้ำ & Rain Shower</div>
                <div class="col-6 col-md-4"><i class="bi bi-wind text-primary me-2"></i>เครื่องปรับอากาศระบบอินเวอร์เตอร์</div>
            </div>
        </div>

        <div class="col-lg-4">
            <div class="card p-4 shadow-sm border-0 rounded-4 sticky-top" style="top: 100px;">
                <span class="text-muted small">ราคามาตรฐานเท่ากันทุกวัน</span>
                <h2 class="fw-bold text-primary mb-3">฿@Model.BasePrice.ToString("N0") <span class="fs-6 text-muted">/ คืน</span></h2>

                <div class="alert alert-success py-2 d-flex align-items-center mb-3">
                    <i class="bi bi-check-circle-fill me-2 fs-5"></i>
                    <span>พร้อมให้บริการ <strong>@ViewBag.AvailableCount</strong> ห้องในขณะนี้</span>
                </div>

                <a asp-controller="Booking" asp-action="Create" asp-route-roomTypeId="@Model.Id" class="btn btn-primary w-100 py-3 fw-bold fs-5">จองห้องพักนี้ทันที</a>
            </div>
        </div>
    </div>
</div>
```

### 6.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`room_types`:** ดำเนินการ **SELECT** รายละเอียดห้อง
- **`rooms`:** ดำเนินการ **SELECT** นับจำนวนห้องที่พร้อมใช้งาน

### 6.7 Output ของระบบ
หน้าจอแสดงข้อมูลห้องพักเชิงลึก ภาพประกอบความคมชัดสูง ไอคอนรายการสิ่งอำนวยความสะดวก และการ์ดแสดงจำนวนห้องว่างพร้อมปุ่มจองทันที

---

## ฟังก์ชันที่ 7: รายการโปรโมชั่นและส่วนลดพิเศษ (Promotions & Exclusive Offers)

### 7.1 ViewModel / Model ที่ใช้
ระบบนำเสนอข้อเสนอพิเศษและสิทธิประโยชน์สมาชิกผ่าน View โดยตรง ร่วมกับระบบ Layout ที่กำหนดความกว้าง Navbar เท่ากันกับทุกหน้าของเว็บไซต์

### 7.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `HomeController`
- **ชื่อ Action:** `Promotions`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี (แสดงรายการโปรโมชั่นทั้งหมด)

### 7.3 Controller Action Code
```csharp
// GET: Home/Promotions
[HttpGet]
public IActionResult Promotions()
{
    return View();
}
```

### 7.4 ลำดับการทำงาน
1. ผู้ใช้คลิกเมนู "โปรโมชั่น" จาก Navbar ด้านบน
2. `HomeController.Promotions` ดึง View `Promotions.cshtml`
3. ระบบแสดงการ์ดโปรโมชั่นหลัก 5 แพ็กเกจ ได้แก่:
   - **Long Stay 3 คืนขึ้นไป:** รับส่วนลด 15%
   - **Early Bird จองล่วงหน้า 30 วัน:** รับส่วนลด 10%
   - **Family Package:** ฟรีอาหารเช้าสำหรับครอบครัว
   - **Welcome Back สมาชิกเก่า:** ลดทันที 500 บาท
   - **Flash Sale 50%:** เมื่อจองหลัง 18:00 น.
4. ผู้ใช้สามารถคลิกปุ่ม "ใช้โปรโมชั่นนี้" เพื่อส่งค่าเข้าสู่ระบบจองห้องพักโดยอัตโนมัติ

### 7.5 ตัวอย่าง View (Views/Home/Promotions.cshtml)
```html
@{
    ViewData["Title"] = "โปรโมชั่นพิเศษ - GRAND HORIZON";
    Layout = "_PromotionLayout";
}

<div class="container my-5">
    <div class="text-center mb-5">
        <span class="badge bg-primary-subtle text-primary px-3 py-2 rounded-pill fw-bold mb-2">EXCLUSIVE OFFERS</span>
        <h2 class="fw-bold">โปรโมชั่นพิเศษจาก GRAND HORIZON</h2>
        <p class="text-muted">ส่วนลดและสิทธิพิเศษที่ถูกคำนวณให้อัตโนมัติในขั้นตอนการชำระเงิน</p>
    </div>

    <div class="row g-4">
        <!-- Promo 1 -->
        <div class="col-md-6 col-lg-4">
            <div class="card h-100 p-4 border-0 shadow-sm rounded-4 position-relative overflow-hidden">
                <span class="badge bg-primary position-absolute top-0 end-0 m-3 py-2 px-3">ส่วนลด 15%</span>
                <i class="bi bi-calendar-range text-primary display-5 mb-3"></i>
                <h4 class="fw-bold">1. Long Stay 3 คืนขึ้นไป</h4>
                <p class="text-muted">พักผ่อนแบบยาวๆ จองติดต่อกัน 3 คืนเป็นต้นไป ระบบปรับลดราคา 15% ให้อัตโนมัติ</p>
                <a asp-controller="Home" asp-action="Rooms" class="btn btn-outline-primary mt-auto">ดูห้องพักที่ร่วมรายการ</a>
            </div>
        </div>

        <!-- Promo 2 -->
        <div class="col-md-6 col-lg-4">
            <div class="card h-100 p-4 border-0 shadow-sm rounded-4 position-relative overflow-hidden">
                <span class="badge bg-success position-absolute top-0 end-0 m-3 py-2 px-3">ส่วนลด 10%</span>
                <i class="bi bi-clock-history text-success display-5 mb-3"></i>
                <h4 class="fw-bold">2. Early Bird จองล่วงหน้า</h4>
                <p class="text-muted">วางแผนล่วงหน้าคุ้มกว่า เพียงจองห้องพักล่วงหน้ามากกว่า 30 วัน รับส่วนลดทันที 10%</p>
                <a asp-controller="Home" asp-action="Rooms" class="btn btn-outline-success mt-auto">จองล่วงหน้าเลย</a>
            </div>
        </div>

        <!-- Promo 3 -->
        <div class="col-md-6 col-lg-4">
            <div class="card h-100 p-4 border-0 shadow-sm rounded-4 position-relative overflow-hidden">
                <span class="badge bg-warning text-dark position-absolute top-0 end-0 m-3 py-2 px-3">ฟรี! อาหารเช้า</span>
                <i class="bi bi-cup-hot text-warning display-5 mb-3"></i>
                <h4 class="fw-bold">3. Family Package</h4>
                <p class="text-muted">เมื่อเลือกจองห้องประเภท Family Room รับฟรีบริการบุฟเฟต์อาหารเช้าสำหรับทุกคนในห้อง</p>
                <a asp-controller="Booking" asp-action="Create" asp-route-roomTypeId="2" class="btn btn-outline-warning mt-auto">จอง Family Package</a>
            </div>
        </div>
    </div>
</div>
```

### 7.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`room_types`:** การเชื่อมโยงลิงก์จองเข้าสู่ประเภทห้องพักที่จัดโปรโมชั่น

### 7.7 Output ของระบบ
หน้าจอโปรโมชั่นจัดเรียงเป็นการ์ดกริดสวยงาม มีป้าย Tag ส่วนลดกำกับชัดเจน และมีปุ่มนำทางสู่การจองโดยตรง

---

## ฟังก์ชันที่ 8: การทำรายการจองห้องพักออนไลน์ (Create Booking)

### 8.1 ViewModel ที่ใช้
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Suphitchaya_0301_L3.Models;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class BookingCreateViewModel
    {
        [Required(ErrorMessage = "กรุณาเลือกประเภทห้องพัก")]
        public int RoomTypeId { get; set; }

        public string? RoomTypeName { get; set; }
        public string? RoomImageUrl { get; set; }
        public decimal RoomPricePerNight { get; set; }

        public int? SelectedRoomId { get; set; }

        [Required(ErrorMessage = "กรุณาระบุชื่อ-นามสกุลผู้เข้าพัก")]
        [StringLength(100, ErrorMessage = "ชื่อต้องมีความยาวไม่เกิน 100 ตัวอักษร")]
        public string GuestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณาระบุอีเมล")]
        [EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
        public string GuestEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณาระบุเบอร์โทรศัพท์ติดต่อ")]
        [Phone(ErrorMessage = "รูปแบบเบอร์โทรศัพท์ไม่ถูกต้อง")]
        public string GuestPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณาเลือกวันที่เช็คอิน")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "กรุณาเลือกวันที่เช็คเอาต์")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Range(1, 10, ErrorMessage = "จำนวนผู้เข้าพักต้องอยู่ระหว่าง 1-10 ท่าน")]
        public int NumberOfGuests { get; set; } = 2;

        public bool BreakfastIncluded { get; set; } = true;

        public string? SpecialRequests { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกวิธีการชำระเงิน")]
        public string PaymentMethod { get; set; } = "พร้อมเพย์ QR";

        public decimal TotalAmount { get; set; }

        public List<RoomType> AvailableRoomTypes { get; set; } = new List<RoomType>();
        public List<Room> AvailableRooms { get; set; } = new List<Room>();
    }
}
```

### 8.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `BookingController`
- **ชื่อ Action:** `Create`
- **HTTP Methods:** `GET` / `POST`
- **พารามิเตอร์ที่รับเข้า:** `BookingCreateViewModel model`

### 8.3 Controller Action Code
```csharp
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
        ModelState.AddModelError("CheckInDate", "วันที่เช็คอินต้องไม่เป็นวันที่ผ่านมาแล้ว");
    }

    if (model.CheckOutDate.Date <= model.CheckInDate.Date)
    {
        ModelState.AddModelError("CheckOutDate", "วันที่เช็คเอาต์ต้องอยู่หลังวันที่เช็คอินอย่างน้อย 1 คืน");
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

    // คำนวณจำนวนคืนและยอดเงินรวม
    var nights = (model.CheckOutDate.Date - model.CheckInDate.Date).Days;
    if (nights < 1) nights = 1;

    var pricePerNight = roomType!.BasePrice;
    var breakfastFee = model.BreakfastIncluded ? (350m * model.NumberOfGuests * nights) : 0m;
    var totalAmount = (pricePerNight * nights) + breakfastFee;

    // 1. ค้นหาห้องว่างพร้อมใช้งานในตาราง rooms
    Room? assignedRoom = null;
    if (model.SelectedRoomId.HasValue)
    {
        assignedRoom = await _context.Rooms
            .FirstOrDefaultAsync(r => r.Id == model.SelectedRoomId.Value && r.Status == "พร้อมใช้งาน");
    }

    assignedRoom ??= await _context.Rooms
        .FirstOrDefaultAsync(r => r.RoomTypeId == model.RoomTypeId && r.Status == "พร้อมใช้งาน");

    // ดึง UserId จาก Session
    int? userId = HttpContext.Session.GetInt32("UserId");

    // 2. สร้างเรคอร์ดการจองในตาราง bookings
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
        Status = "ยืนยันแล้ว",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    // 3. ปรับสถานะห้องพักเป็น 'ไม่ว่าง (มีผู้เข้าพัก)'
    if (assignedRoom != null)
    {
        assignedRoom.Status = "ไม่ว่าง (มีผู้เข้าพัก)";
    }

    _context.Bookings.Add(booking);
    await _context.SaveChangesAsync();

    // 4. บันทึกข้อมูลการชำระเงินในตาราง payments
    var paymentCode = $"#PAY-{Random.Shared.Next(100, 999)}";
    var payment = new Payment
    {
        PaymentCode = paymentCode,
        BookingId = booking.Id,
        PayerName = model.GuestName.Trim(),
        Amount = totalAmount,
        PaymentMethod = model.PaymentMethod,
        Status = "อนุมัติ",
        PaymentDate = DateTime.UtcNow,
        ApprovedAt = DateTime.UtcNow,
        Notes = $"ชำระเงินจองห้องพัก {roomType.Name} ผ่าน {model.PaymentMethod} เรียบร้อยแล้ว"
    };

    _context.Payments.Add(payment);
    await _context.SaveChangesAsync();

    TempData["SuccessMessage"] = $"จองห้องพักสำเร็จ! รหัสการจอง: {booking.BookingCode}";
    return RedirectToAction(nameof(Confirmation), new { id = booking.Id });
}
```

### 8.4 ลำดับการทำงาน
1. ผู้ใช้กดปุ่ม "จองห้องพัก" ส่งค่า `roomTypeId` เข้าสู่ Action `Create (GET)`
2. ระบบตรวจสอบ Session หากผู้ใช้ล็อกอินอยู่ จะนำชื่อ อีเมล และเบอร์โทรศัพท์มากรอกในฟอร์มให้โดยอัตโนมัติ
3. ผู้ใช้เลือกวันที่เช็คอิน เช็คเอาต์ ตัวเลือกอาหารเช้า และห้องที่ต้องการ
4. เมื่อกด "ยืนยันการจอง" Controller Action `Create (POST)` ตรวจสอบความถูกต้องของวันและห้องว่าง
5. สร้างรหัสการจอง `#GH-2026-XXXX` บันทึกลงตาราง `bookings`
6. ปรับปรุงสถานะห้องในตาราง `rooms` เป็น `'ไม่ว่าง (มีผู้เข้าพัก)'` เพื่อป้องกันการจองซ้ำ
7. สร้างเรคอร์ดการชำระเงินในตาราง `payments`
8. ส่งผู้ใช้ต่อไปยังหน้าออกใบยืนยันการจอง E-Voucher (`Booking/Confirmation`)

### 8.5 ตัวอย่าง View (Views/Booking/Create.cshtml)
```html
@model Suphitchaya_0301_L3.Viewmodels.BookingCreateViewModel
@{
    ViewData["Title"] = "ทำรายการจองห้องพัก";
    Layout = "_BookingLayout";
}

<div class="container my-5">
    <div class="row g-4">
        <!-- ฝั่งกรอกข้อมูลผู้จอง -->
        <div class="col-lg-8">
            <div class="card p-4 border-0 shadow-sm rounded-4">
                <h4 class="fw-bold mb-4"><i class="bi bi-card-checklist me-2 text-primary"></i>รายละเอียดการจองห้องพัก</h4>
                <form asp-action="Create" method="post">
                    @Html.AntiForgeryToken()
                    <input type="hidden" asp-for="RoomTypeId" />

                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label asp-for="CheckInDate" class="form-label fw-semibold">วันที่เช็คอิน *</label>
                            <input asp-for="CheckInDate" class="form-control" type="date" />
                        </div>
                        <div class="col-md-6">
                            <label asp-for="CheckOutDate" class="form-label fw-semibold">วันที่เช็คเอาต์ *</label>
                            <input asp-for="CheckOutDate" class="form-control" type="date" />
                        </div>
                    </div>

                    <h5 class="fw-bold mb-3">ข้อมูลผู้เข้าพักหลัก</h5>
                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label asp-for="GuestName" class="form-label">ชื่อ-นามสกุล *</label>
                            <input asp-for="GuestName" class="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label asp-for="GuestEmail" class="form-label">อีเมลติดต่อ *</label>
                            <input asp-for="GuestEmail" class="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label asp-for="GuestPhone" class="form-label">เบอร์โทรศัพท์ *</label>
                            <input asp-for="GuestPhone" class="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label asp-for="NumberOfGuests" class="form-label">จำนวนผู้เข้าพัก</label>
                            <input asp-for="NumberOfGuests" class="form-control" type="number" min="1" max="10" />
                        </div>
                    </div>

                    <div class="form-check form-switch mb-4 p-3 bg-light rounded-3 ms-0 ps-5">
                        <input class="form-check-input" type="checkbox" asp-for="BreakfastIncluded" id="breakfastCheck" checked />
                        <label class="form-check-label fw-semibold" for="breakfastCheck">
                            รับบริการอาหารเช้าบุฟเฟต์นานาชาติ (+฿350 / ท่าน / วัน)
                        </label>
                    </div>

                    <button type="submit" class="btn btn-primary w-100 py-3 fw-bold fs-5">ยืนยันการจองและชำระเงิน &rarr;</button>
                </form>
            </div>
        </div>

        <!-- ฝั่งสรุปคำสั่งซื้อ -->
        <div class="col-lg-4">
            <div class="card p-4 border-0 shadow-sm rounded-4 sticky-top" style="top: 100px;">
                <h5 class="fw-bold mb-3">สรุปข้อมูลห้องพัก</h5>
                <img src="@Model.RoomImageUrl" class="img-fluid rounded-3 mb-3" alt="@Model.RoomTypeName" />
                <h5 class="fw-bold">@Model.RoomTypeName</h5>
                <div class="d-flex justify-content-between my-2">
                    <span class="text-muted">ราคาต่อคืน</span>
                    <span class="fw-semibold">฿@Model.RoomPricePerNight.ToString("N0")</span>
                </div>
            </div>
        </div>
    </div>
</div>
```

### 8.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`room_types`:** ดำเนินการ **SELECT** ตรวจสอบราคา
- **`rooms`:** ดำเนินการ **SELECT** ค้นหาห้องว่าง และ **UPDATE** ปรับสถานะเป็นไม่ว่าง
- **`bookings`:** ดำเนินการ **INSERT** รายการจองใหม่
- **`payments`:** ดำเนินการ **INSERT** รายการชำระเงิน

### 8.7 Output ของระบบ
หน้าจอแบบฟอร์มการจองห้องพัก 2 คอลัมน์ ฝั่งซ้ายเป็นฟอร์มข้อมูลผู้เข้าพักและตัวเลือกเสริม ฝั่งขวาเป็นการ์ดสรุปคำสั่งซื้อพร้อมรูปภาพห้องพัก


---

## ฟังก์ชันที่ 9: การแสดงใบยืนยันการจองและออก E-Voucher (Booking Confirmation)

### 9.1 Model ที่ใช้
ระบบใช้ Entity Model `Booking` ที่ทำการ Eager Loading ข้อมูลที่เกี่ยวข้องทั้งหมด:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class Booking
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public virtual User? User { get; set; }
    public int? RoomId { get; set; }
    public virtual Room? Room { get; set; }
    public int RoomTypeId { get; set; }
    public virtual RoomType? RoomType { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;
    public string? GuestPhone { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int NumberOfNights { get; set; } = 1;
    public int NumberOfGuests { get; set; } = 1;
    public bool BreakfastIncluded { get; set; } = false;
    public string? SpecialRequests { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "ยืนยันแล้ว";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
```

### 9.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `BookingController`
- **ชื่อ Action:** `Confirmation`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** `int id`

### 9.3 Controller Action Code
```csharp
// GET: Booking/Confirmation/5
[HttpGet]
public async Task<IActionResult> Confirmation(int id)
{
    var booking = await _context.Bookings
        .Include(b => b.RoomType)
        .Include(b => b.Room)
        .Include(b => b.Payments)
        .FirstOrDefaultAsync(b => b.Id == id);

    if (booking == null)
    {
        return NotFound();
    }

    return View(booking);
}
```

### 9.4 ลำดับการทำงาน
1. หลังจากจองห้องสำเร็จ ระบบ Redirect มายัง `/Booking/Confirmation/{id}`
2. Controller Action `Confirmation` ดึงข้อมูลการจองตาม `id` พร้อม Join ข้อมูล `RoomType`, `Room` (หมายเลขห้อง), และ `Payments`
3. ส่งข้อมูล Entity `Booking` ไปยัง View `Confirmation.cshtml`
4. หน้า View ทำการจัดรูปแบบเอกสารเป็น **E-Voucher สากล**: มีรหัส QR Code จำลอง, บาร์โค้ด, ตราประทับ "ยืนยันการจองแล้ว", รายละเอียดวันเวลาเช็คอิน-เช็คเอาต์, ยอดชำระเงิน และปุ่มสั่งพิมพ์ (Print E-Voucher)

### 9.5 ตัวอย่าง View (Views/Booking/Confirmation.cshtml)
```html
@model Suphitchaya_0301_L3.Models.Booking
@{
    ViewData["Title"] = "ใบยืนยันการจองห้องพัก (E-Voucher)";
    Layout = "_BookingLayout";
}

<div class="container my-5">
    <div class="text-center mb-4">
        <i class="bi bi-check-circle-fill text-success display-3"></i>
        <h2 class="fw-bold mt-2">การจองห้องพักได้รับการยืนยันเรียบร้อยแล้ว</h2>
        <p class="text-muted">ขอบพระคุณที่เลือกพักผ่อนกับ GRAND HORIZON HOTEL & RESORT</p>
    </div>

    <!-- บัตร E-Voucher -->
    <div class="card voucher-card shadow-lg border-0 rounded-4 mx-auto p-4 p-md-5" style="max-width: 800px;">
        <div class="d-flex justify-content-between align-items-center border-bottom pb-4 mb-4">
            <div>
                <h3 class="fw-bold text-primary mb-0">GRAND HORIZON</h3>
                <span class="text-muted small">HOTEL & RESORT • OFFICIAL E-VOUCHER</span>
            </div>
            <div class="text-end">
                <span class="badge bg-success py-2 px-3 fs-6 rounded-pill">สถานะ: @Model.Status</span>
                <div class="fw-bold text-secondary mt-1">รหัสการจอง: @Model.BookingCode</div>
            </div>
        </div>

        <div class="row g-4 mb-4">
            <div class="col-sm-6">
                <span class="text-muted small">ชื่อผู้เข้าพัก</span>
                <h5 class="fw-bold text-dark">@Model.GuestName</h5>
                <span class="text-muted small">อีเมลติดต่อ:</span> @Model.GuestEmail
            </div>
            <div class="col-sm-6 text-sm-end">
                <span class="text-muted small">ห้องพักที่จัดสรร</span>
                <h5 class="fw-bold text-primary">ห้อง @(Model.Room?.RoomNumber ?? "จัดสรร ณ วันเข้าพัก")</h5>
                <span class="text-muted small">ประเภท: @Model.RoomType?.Name</span>
            </div>
        </div>

        <div class="p-3 bg-light rounded-3 mb-4">
            <div class="row text-center g-2">
                <div class="col-4">
                    <span class="text-muted small">วันเช็คอิน</span>
                    <h6 class="fw-bold mb-0">@Model.CheckInDate.ToString("dd/MM/yyyy")</h6>
                </div>
                <div class="col-4 border-start border-end">
                    <span class="text-muted small">วันเช็คเอาต์</span>
                    <h6 class="fw-bold mb-0">@Model.CheckOutDate.ToString("dd/MM/yyyy")</h6>
                </div>
                <div class="col-4">
                    <span class="text-muted small">ระยะเวลา</span>
                    <h6 class="fw-bold mb-0">@Model.NumberOfNights คืน</h6>
                </div>
            </div>
        </div>

        <div class="d-flex justify-content-between align-items-center pt-3 border-top">
            <div>
                <span class="text-muted small">ยอดรวมทั้งสิ้น (ชำระแล้ว)</span>
                <h3 class="fw-bold text-success mb-0">฿@Model.TotalAmount.ToString("N0")</h3>
            </div>
            <div class="d-flex gap-2">
                <button onclick="window.print()" class="btn btn-outline-dark px-3"><i class="bi bi-printer me-2"></i>พิมพ์ E-Voucher</button>
                <a asp-action="MyBookings" class="btn btn-primary px-3">ดูรายการจองทั้งหมด</a>
            </div>
        </div>
    </div>
</div>
```

### 9.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`bookings`:** ดำเนินการ **SELECT** รายละเอียดการจอง
- **`rooms`:** ดำเนินการ **SELECT** หมายเลขห้อง
- **`room_types`:** ดำเนินการ **SELECT** ข้อมูลประเภทห้อง
- **`payments`:** ดำเนินการ **SELECT** รายละเอียดการชำระเงิน

### 9.7 Output ของระบบ
หน้าจอแสดงใบรับรอง E-Voucher ระดับสากล ป้ายสถานะสีเขียวยืนยันความสำเร็จ และฟังก์ชันการสั่งพิมพ์เป็นเอกสาร PDF ผ่านเบราว์เซอร์

---

## ฟังก์ชันที่ 10: การตรวจสอบประวัติการจองห้องพักของฉัน (My Bookings)

### 10.1 ViewModel ที่ใช้
```csharp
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
```

### 10.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `BookingController`
- **ชื่อ Action:** `MyBookings`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี (ดึงข้อมูลผู้ใช้จาก Session)

### 10.3 Controller Action Code
```csharp
// GET: Booking/MyBookings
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
```

### 10.4 ลำดับการทำงาน
1. ผู้ใช้คลิกเมนู "การจองของฉัน" (My Bookings) บน Navbar
2. Controller Action ตรวจสอบสถานะการเข้าสู่ระบบผ่าน Session
3. หากผู้ใช้ล็อกอิน ดึงรายการจองจากตาราง `bookings` ที่ตรงกับ `UserId` หรือ `GuestEmail`
4. จัดเรียงข้อมูลตามวันเวลาล่าสุด (`OrderByDescending(b => b.CreatedAt)`)
5. ส่ง ViewModel ไปยัง `MyBookings.cshtml`
6. หากยังไม่ล็อกอิน หน้าเว็บจะแสดงกล่องแนะนำให้เข้าสู่ระบบอย่างเป็นมิตร พร้อมปุ่ม "เข้าสู่ระบบ" และ "ค้นหาห้องพัก"

### 10.5 ตัวอย่าง View (Views/Booking/MyBookings.cshtml)
```html
@model Suphitchaya_0301_L3.Viewmodels.MyBookingsViewModel
@{
    ViewData["Title"] = "การจองของฉัน - GRAND HORIZON";
    Layout = "_BookingLayout";
}

<div class="container my-5">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1">การจองของฉัน</h3>
            <p class="text-muted mb-0">ตรวจสอบ รายละเอียดวันเวลาที่จอง และสถานะการชำระเงินของห้องพักทั้งหมด</p>
        </div>
        <a asp-controller="Home" asp-action="Rooms" class="btn btn-primary"><i class="bi bi-plus-lg me-1"></i>จองห้องพักเพิ่ม</a>
    </div>

    @if (!Model.IsLoggedIn)
    {
        <div class="card text-center p-5 border-0 shadow-sm rounded-4">
            <i class="bi bi-calendar-x display-1 text-primary mb-3"></i>
            <h4 class="fw-bold">ไม่พบข้อมูลการจองห้องพัก</h4>
            <p class="text-muted">ไม่พบบัญชีรายการจอง เนื่องจากคุณยังไม่ได้เข้าสู่ระบบ กรุณาเข้าสู่ระบบเพื่อเทียบดูรายการจองของคุณ</p>
            <div class="mt-3">
                <a asp-controller="Account" asp-action="Login" class="btn btn-primary px-4 py-2 me-2">เข้าสู่ระบบ</a>
                <a asp-controller="Home" asp-action="Rooms" class="btn btn-outline-primary px-4 py-2">ค้นหาห้องพัก</a>
            </div>
        </div>
    }
    else if (!Model.Bookings.Any())
    {
        <div class="alert alert-info p-4 rounded-4 text-center">คุณยังไม่มีประวัติการจองห้องพักในขณะนี้</div>
    }
    else
    {
        @foreach (var item in Model.Bookings)
        {
            <div class="card mb-3 border-0 shadow-sm rounded-4 p-4">
                <div class="d-flex justify-content-between align-items-center flex-wrap">
                    <div>
                        <span class="badge bg-primary-subtle text-primary mb-2">รหัสการจอง: @item.BookingCode</span>
                        <h5 class="fw-bold mb-1">@item.RoomType?.Name (ห้อง @(item.Room?.RoomNumber ?? "รอจัดสรร"))</h5>
                        <div class="text-muted small">
                            <i class="bi bi-calendar-check me-1"></i>@item.CheckInDate.ToString("dd/MM/yyyy") - @item.CheckOutDate.ToString("dd/MM/yyyy") (@item.NumberOfNights คืน)
                        </div>
                    </div>
                    <div class="text-end mt-2 mt-sm-0">
                        <h4 class="fw-bold text-success mb-2">฿@item.TotalAmount.ToString("N0")</h4>
                        <a asp-action="Confirmation" asp-route-id="@item.Id" class="btn btn-outline-primary btn-sm px-3">ดูใบ E-Voucher</a>
                    </div>
                </div>
            </div>
        }
    }
</div>
```

### 10.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`users`:** ดำเนินการ **SELECT** ตรวจสอบตัวตนผู้ใช้
- **`bookings`:** ดำเนินการ **SELECT** ดึงรายการจองของผู้ใช้
- **`rooms`:** ดำเนินการ **SELECT** ดึงหมายเลขห้อง

### 10.7 Output ของระบบ
หน้าจอแสดงรายการประวัติการจองห้องพักของสมาชิก พร้อมการ์ดข้อมูลและปุ่มเปิดดูใบยืนยันการจอง E-Voucher

---

## ฟังก์ชันที่ 11: การแจ้งชำระเงินและแนบหลักฐานสลิปโอนเงิน (Submit Payment Slip)

### 11.1 Model ที่ใช้
ระบบใช้ Entity Model `Payment` ในการรับข้อมูลสลิปและบันทึกลงในระบบ:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class Payment
{
    public int Id { get; set; }
    public string PaymentCode { get; set; } = string.Empty;
    public int BookingId { get; set; }
    public virtual Booking? Booking { get; set; }
    public string PayerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "พร้อมเพย์ QR";
    public string? SlipImageUrl { get; set; }
    public string Status { get; set; } = "รอการตรวจสอบ";
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByUserId { get; set; }
    public string? Notes { get; set; }
}
```

### 11.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `BookingController`
- **ชื่อ Action:** `SubmitPayment`
- **HTTP Method:** `POST`
- **พารามิเตอร์ที่รับเข้า:** `int bookingId`, `decimal amount`, `string paymentMethod`, `IFormFile? slipImage`

### 11.3 Controller Action Code
```csharp
// POST: Booking/SubmitPayment
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> SubmitPayment(int bookingId, decimal amount, string paymentMethod, IFormFile? slipImage)
{
    var booking = await _context.Bookings.FindAsync(bookingId);
    if (booking == null)
    {
        return NotFound();
    }

    string? slipPath = null;
    if (slipImage != null && slipImage.Length > 0)
    {
        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(slipImage.FileName)}";
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "slips");
        Directory.CreateDirectory(uploadsFolder);
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await slipImage.CopyToAsync(fileStream);
        }
        slipPath = $"/uploads/slips/{fileName}";
    }

    var payment = new Payment
    {
        PaymentCode = $"#PAY-{Random.Shared.Next(100, 999)}",
        BookingId = booking.Id,
        PayerName = booking.GuestName,
        Amount = amount,
        PaymentMethod = paymentMethod,
        SlipImageUrl = slipPath,
        Status = "รอการตรวจสอบ",
        PaymentDate = DateTime.UtcNow,
        Notes = "แนบหลักฐานสลิปการโอนเงินเรียบร้อยแล้ว รอเจ้าหน้าที่การเงินตรวจสอบ"
    };

    _context.Payments.Add(payment);
    await _context.SaveChangesAsync();

    TempData["SuccessMessage"] = "ส่งหลักฐานการชำระเงินเรียบร้อยแล้ว เจ้าหน้าที่จะดำเนินการตรวจสอบโดยเร็วที่สุด";
    return RedirectToAction(nameof(MyBookings));
}
```

### 11.4 ลำดับการทำงาน
1. ผู้ใช้เลือกรายการจองที่มีสถานะ "รอชำระเงิน" และคลิกแจ้งชำระเงิน
2. ระบบแสดงฟอร์มแนบไฟล์ภาพสลิปโอนเงิน (Image Upload) และยอดเงิน
3. Controller Action `SubmitPayment (POST)` ตรวจสอบและบันทึกไฟล์ภาพสลิปลงโฟลเดอร์ `wwwroot/uploads/slips`
4. สร้างเรคอร์ดในตาราง `payments` สถานะเป็น `'รอการตรวจสอบ'`
5. แจ้งเตือนผู้ใช้ว่าส่งหลักฐานสำเร็จ และนำส่งเข้าคิวตรวจสอบของแผนกการเงิน

### 11.5 ตัวอย่าง View Snippet สำหรับแนบสลิป
```html
<form asp-action="SubmitPayment" method="post" enctype="multipart/form-data">
    @Html.AntiForgeryToken()
    <input type="hidden" name="bookingId" value="@Model.Id" />
    <input type="hidden" name="amount" value="@Model.TotalAmount" />

    <div class="mb-3">
        <label class="form-label fw-semibold">ช่องทางการชำระเงิน</label>
        <select name="paymentMethod" class="form-select">
            <option value="พร้อมเพย์ QR">พร้อมเพย์ QR (PromptPay)</option>
            <option value="โอนเงินผ่านธนาคาร">โอนเงินผ่านบัญชีธนาคาร</option>
        </select>
    </div>

    <div class="mb-3">
        <label class="form-label fw-semibold">แนบภาพสลิปโอนเงิน *</label>
        <input type="file" name="slipImage" class="form-control" accept="image/*" required />
    </div>

    <button type="submit" class="btn btn-primary w-100 py-2">ส่งหลักฐานการชำระเงิน</button>
</form>
```

### 11.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`payments`:** ดำเนินการ **INSERT** ข้อมูลสลิปและเส้นทางไฟล์
- **`bookings`:** ดำเนินการ **SELECT** ตรวจสอบยอดเงินการจอง

### 11.7 Output ของระบบ
หน้าจอแจ้งชำระเงินพร้อมกล่องอัปโหลดรูปภาพสลิป และระบบแจ้งเตือนสีเขียวเมื่อส่งหลักฐานสำเร็จ

---

## ฟังก์ชันที่ 12: แดชบอร์ดภาพรวมผู้ดูแลระบบ (Admin Dashboard Overview)

### 12.1 ViewModel ที่ใช้
```csharp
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
```

### 12.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `Index`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี

### 12.3 Controller Action Code
```csharp
// GET: Admin/Index
public async Task<IActionResult> Index()
{
    // ตรวจสอบสิทธิ์ Admin หรือบุคลากรฝ่ายบริหาร
    var userRole = HttpContext.Session.GetString("UserRole");
    if (string.IsNullOrEmpty(userRole) || 
        (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) && 
         !userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase)))
    {
        return RedirectToAction("Login", "Account");
    }

    var totalBookings = await _context.Bookings.CountAsync();
    var totalRooms = await _context.Rooms.CountAsync();
    var availableRooms = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน");
    var totalUsers = await _context.Users.CountAsync();

    var currentMonth = DateTime.UtcNow.Month;
    var currentYear = DateTime.UtcNow.Year;
    var monthlyRevenue = await _context.Bookings
        .Where(b => b.CreatedAt.Month == currentMonth && b.CreatedAt.Year == currentYear && b.Status != "ยกเลิก")
        .SumAsync(b => b.TotalAmount);

    var recentBookings = await _context.Bookings
        .Include(b => b.RoomType)
        .Include(b => b.Room)
        .OrderByDescending(b => b.CreatedAt)
        .Take(5)
        .ToListAsync();

    var viewModel = new AdminDashboardViewModel
    {
        TotalBookingsCount = totalBookings,
        TotalRoomsCount = totalRooms,
        AvailableRoomsCount = availableRooms,
        TotalUsersCount = totalUsers,
        MonthlyRevenue = monthlyRevenue,
        RecentBookings = recentBookings
    };

    return View(viewModel);
}
```

### 12.4 ลำดับการทำงาน
1. ผู้ดูแลระบบเข้าสู่ URL `/Admin` หรือ `/Admin/Index`
2. ระบบตรวจสอบ Session ว่าเป็นบทบาท `Admin` หรือ `Manager` หรือไม่ หากไม่ใช่จะปฏิเสธการเข้าถึงและ Redirect สู่หน้า Login
3. ทำการคิวรีข้อมูลสถิติจากฐานข้อมูล:
   - นับจำนวนการจองทั้งหมด (`Bookings.CountAsync()`)
   - นับจำนวนห้องว่างและห้องทั้งหมด 50 ห้อง (`Rooms.CountAsync()`)
   - นับจำนวนผู้ใช้งานในระบบ (`Users.CountAsync()`)
   - รวมยอดรายได้ของเดือนปัจจุบัน
   - ดึงรายการจองล่าสุด 5 รายการ
4. ส่งผลลัพธ์ผ่าน `AdminDashboardViewModel` สู่หน้า View `Admin/Index.cshtml`

### 12.5 ตัวอย่าง View (Views/Admin/Index.cshtml)
```html
@model Suphitchaya_0301_L3.Viewmodels.AdminDashboardViewModel
@{
    ViewData["Title"] = "แดชบอร์ดผู้ดูแลระบบ - GRAND HORIZON";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <h3 class="fw-bold mb-4">แดชบอร์ดภาพรวมระบบบริหารจัดการโรงแรม</h3>

    <!-- แถวการ์ดสถิติ 4 ใบ -->
    <div class="row g-3 mb-4">
        <div class="col-xl-3 col-md-6">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-primary text-white">
                <span class="small text-white-50">ยอดการจองทั้งหมด</span>
                <h2 class="fw-bold mt-1 mb-0">@Model.TotalBookingsCount รายการ</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-success text-white">
                <span class="small text-white-50">ห้องพักพร้อมให้บริการ</span>
                <h2 class="fw-bold mt-1 mb-0">@Model.AvailableRoomsCount / @Model.TotalRoomsCount ห้อง</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-info text-white">
                <span class="small text-white-50">ผู้ใช้งานในระบบ</span>
                <h2 class="fw-bold mt-1 mb-0">@Model.TotalUsersCount บัญชี</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-dark text-white">
                <span class="small text-white-50">รายได้ประจำเดือนนี้</span>
                <h2 class="fw-bold mt-1 mb-0">฿@Model.MonthlyRevenue.ToString("N0")</h2>
            </div>
        </div>
    </div>

    <!-- ตารางการจองล่าสุด -->
    <div class="card border-0 shadow-sm rounded-4 p-4">
        <h5 class="fw-bold mb-3">รายการจองห้องพักล่าสุด</h5>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>รหัสการจอง</th>
                        <th>ชื่อผู้เข้าพัก</th>
                        <th>ประเภทห้อง</th>
                        <th>ห้อง</th>
                        <th>วันที่เข้าพัก</th>
                        <th>ยอดเงิน</th>
                        <th>สถานะ</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var bk in Model.RecentBookings)
                    {
                        <tr>
                            <td class="fw-bold text-primary">@bk.BookingCode</td>
                            <td>@bk.GuestName</td>
                            <td>@bk.RoomType?.Name</td>
                            <td><span class="badge bg-secondary">@(bk.Room?.RoomNumber ?? "รอจัดสรร")</span></td>
                            <td>@bk.CheckInDate.ToString("dd/MM/yyyy")</td>
                            <td class="fw-bold">฿@bk.TotalAmount.ToString("N0")</td>
                            <td><span class="badge bg-success">@bk.Status</span></td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 12.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`bookings`:** ดำเนินการ **SELECT** นับจำนวนและรวมยอดเงิน
- **`rooms`:** ดำเนินการ **SELECT** นับจำนวนห้องตามสถานะ
- **`users`:** ดำเนินการ **SELECT** นับจำนวนผู้ใช้

### 12.7 Output ของระบบ
หน้าจอแผงควบคุมหลักของผู้ดูแลระบบ แสดงการ์ดตัวเลขสรุป 4 มิติสำคัญ และตารางแสดงรายการจองล่าสุดที่อัปเดตแบบเรียลไทม์


---

## ฟังก์ชันที่ 13: การจัดการรายการจองห้องพักในระบบหลังบ้าน (Admin Booking Management)

### 13.1 Model ที่ใช้
ระบบใช้ Entity Model `Booking` ที่โหลด Navigation Properties `RoomType`, `Room`, และ `Payments`

### 13.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `BookingList`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** `string? search`, `string? status`

### 13.3 Controller Action Code
```csharp
// GET: Admin/BookingList
public async Task<IActionResult> BookingList(string? search, string? status)
{
    var query = _context.Bookings
        .Include(b => b.RoomType)
        .Include(b => b.Room)
        .Include(b => b.Payments)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(b => b.BookingCode.Contains(search) || 
                                 b.GuestName.Contains(search) || 
                                 b.GuestEmail.Contains(search));
    }

    if (!string.IsNullOrWhiteSpace(status) && status != "all")
    {
        query = query.Where(b => b.Status == status);
    }

    var bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();

    ViewBag.Search = search;
    ViewBag.Status = status;

    return View(bookings);
}
```

### 13.4 ลำดับการทำงาน
1. ผู้ดูแลระบบเปิดเมนู "รายการจองห้องพัก" (`/Admin/BookingList`)
2. Controller Action ตรวจสอบเงื่อนไขค้นหาด้วยรหัสการจอง หรือชื่อผู้เข้าพัก หรือกรองตามสถานะ
3. ดึงข้อมูลรายการจองทั้งหมดจากตาราง `bookings` ในฐานข้อมูล `grandhorizondb`
4. แสดงผลเป็นตารางพร้อมปุ่มเปลี่ยนสถานะ และลิงก์ดูรายละเอียดการชำระเงิน

### 13.5 ตัวอย่าง View (Views/Admin/BookingList.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.Booking>
@{
    ViewData["Title"] = "จัดการรายการจองห้องพัก - Admin";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="fw-bold mb-0">รายการจองห้องพักทั้งหมด</h3>
        <span class="badge bg-primary fs-6 px-3 py-2">ทั้งหมด @Model.Count() รายการ</span>
    </div>

    <div class="card border-0 shadow-sm rounded-4 p-4">
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>รหัสการจอง</th>
                        <th>ชื่อผู้เข้าพัก</th>
                        <th>ประเภทห้อง</th>
                        <th>หมายเลขห้อง</th>
                        <th>ช่วงเวลาเข้าพัก</th>
                        <th>ยอดรวม</th>
                        <th>สถานะการจอง</th>
                        <th>จัดการ</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var item in Model)
                    {
                        <tr>
                            <td class="fw-bold text-primary">@item.BookingCode</td>
                            <td>
                                <div>@item.GuestName</div>
                                <small class="text-muted">@item.GuestEmail</small>
                            </td>
                            <td>@item.RoomType?.Name</td>
                            <td><span class="badge bg-secondary">@(item.Room?.RoomNumber ?? "รอจัดสรร")</span></td>
                            <td>@item.CheckInDate.ToString("dd/MM/yyyy") - @item.CheckOutDate.ToString("dd/MM/yyyy")</td>
                            <td class="fw-bold text-success">฿@item.TotalAmount.ToString("N0")</td>
                            <td>
                                <span class="badge @(item.Status == "ยืนยันแล้ว" ? "bg-success" : (item.Status == "รอชำระเงิน" ? "bg-warning text-dark" : "bg-danger"))">
                                    @item.Status
                                </span>
                            </td>
                            <td>
                                <form asp-action="UpdateBookingStatus" method="post" class="d-inline">
                                    <input type="hidden" name="bookingId" value="@item.Id" />
                                    <select name="status" class="form-select form-select-sm d-inline-block w-auto" onchange="this.form.submit()">
                                        <option value="รอชำระเงิน" selected="@(item.Status == "รอชำระเงิน")">รอชำระเงิน</option>
                                        <option value="ยืนยันแล้ว" selected="@(item.Status == "ยืนยันแล้ว")">ยืนยันแล้ว</option>
                                        <option value="เข้าพักเรียบร้อยแล้ว" selected="@(item.Status == "เข้าพักเรียบร้อยแล้ว")">เข้าพักแล้ว</option>
                                        <option value="ยกเลิก" selected="@(item.Status == "ยกเลิก")">ยกเลิก</option>
                                    </select>
                                </form>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 13.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`bookings`:** ดำเนินการ **SELECT** รายการจองทั้งหมด

### 13.7 Output ของระบบ
ตารางแสดงรายการจองห้องพักในระบบหลังบ้านแบบครบถ้วน พร้อมดรอปดาวน์เลือกปรับเปลี่ยนสถานะการจองได้ทันที

---

## ฟังก์ชันที่ 14: การอัปเดตสถานะการจองห้องพัก (Update Booking Status)

### 14.1 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `UpdateBookingStatus`
- **HTTP Method:** `POST`
- **พารามิเตอร์ที่รับเข้า:** `int bookingId`, `string status`

### 14.2 Controller Action Code
```csharp
// POST: Admin/UpdateBookingStatus
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> UpdateBookingStatus(int bookingId, string status)
{
    var booking = await _context.Bookings
        .Include(b => b.Room)
        .FirstOrDefaultAsync(b => b.Id == bookingId);

    if (booking != null)
    {
        booking.Status = status;
        booking.UpdatedAt = DateTime.UtcNow;

        // หากยกเลิกการจอง ให้คืนสถานะห้องพักเป็น "พร้อมใช้งาน"
        if (status == "ยกเลิก" && booking.Room != null)
        {
            booking.Room.Status = "พร้อมใช้งาน";
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"ปรับปรุงสถานะการจอง {booking.BookingCode} เป็น '{status}' เรียบร้อยแล้ว";
    }

    return RedirectToAction(nameof(BookingList));
}
```

### 14.3 ลำดับการทำงาน
1. ผู้ดูแลระบบเปลี่ยนค่า Dropdown สถานะการจองในตาราง
2. JavaScript สั่ง Submit แบบฟอร์มส่ง `bookingId` และ `status` ไปยัง `AdminController.UpdateBookingStatus`
3. ค้นหารายการจองในตาราง `bookings`
4. อัปเดตฟิลด์ `Status` และ `UpdatedAt`
5. หากสถานะถูกเปลี่ยนเป็น `'ยกเลิก'` ระบบจะคืนสถานะห้องพักในตาราง `rooms` กลับเป็น `'พร้อมใช้งาน'` ทันที
6. บันทึกข้อมูลและแจ้งผลสำเร็จผ่าน TempData

### 14.4 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`bookings`:** ดำเนินการ **UPDATE** สถานะการจอง
- **`rooms`:** ดำเนินการ **UPDATE** คืนสถานะห้องว่าง (กรณีมีการยกเลิก)

### 14.5 Output ของระบบ
หน้าจอแสดงข้อความ Alert สีเขียวแจ้งว่าสถานะการจองได้รับการปรับปรุงเรียบร้อยแล้ว

---

## ฟังก์ชันที่ 15: การบริหารจัดการห้องพัก 50 ห้อง 5 ชั้น (Room & Floor Management)

### 15.1 Model ที่ใช้
ระบบใช้ Entity Model `Room` พร้อมสัมพันธ์กับ `RoomType`:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Floor { get; set; } = 1;
    public int RoomTypeId { get; set; }
    public virtual RoomType? RoomType { get; set; }
    public decimal PricePerNight { get; set; }
    public string Status { get; set; } = "พร้อมใช้งาน";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 15.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `RoomManagement` [GET], `UpdateRoomStatus` [POST]
- **พารามิเตอร์ที่รับเข้า:** `int? floor`, `string? status` (สำหรับ GET) และ `int roomId`, `string status` (สำหรับ POST)

### 15.3 Controller Action Code
```csharp
// GET: Admin/RoomManagement
public async Task<IActionResult> RoomManagement(int? floor, string? status)
{
    var query = _context.Rooms
        .Include(r => r.RoomType)
        .AsQueryable();

    if (floor.HasValue && floor.Value > 0)
    {
        query = query.Where(r => r.Floor == floor.Value);
    }

    if (!string.IsNullOrWhiteSpace(status) && status != "all")
    {
        query = query.Where(r => r.Status == status);
    }

    var rooms = await query.OrderBy(r => r.Floor).ThenBy(r => r.RoomNumber).ToListAsync();

    ViewBag.SelectedFloor = floor;
    ViewBag.SelectedStatus = status;

    return View(rooms);
}

// POST: Admin/UpdateRoomStatus
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> UpdateRoomStatus(int roomId, string status)
{
    var room = await _context.Rooms.FindAsync(roomId);
    if (room != null)
    {
        room.Status = status;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"อัปเดตสถานะห้อง {room.RoomNumber} เป็น '{status}' สำเร็จ";
    }

    return RedirectToAction(nameof(RoomManagement));
}
```

### 15.4 ลำดับการทำงาน
1. ผู้ดูแลระบบเข้าเมนู "จัดการห้องพัก" (`/Admin/RoomManagement`)
2. Controller Action ดึงข้อมูลห้องพักทั้งหมด 50 ห้อง (ชั้น 1 ถึง ชั้น 5)
3. ส่งข้อมูลสู่ View แสดงผลแบบ **Floor-by-Floor Grid (ผังห้อง 5 ชั้น)**
4. แต่ละการ์ดห้องพักแสดงหมายเลขห้อง เช่น 101, 205, 510 และสีประจำสถานะ:
   - **สีเขียว:** พร้อมใช้งาน (Available)
   - **สีแดง:** มีผู้เข้าพัก (Occupied)
   - **สีส้ม:** ทำความสะอาด (Cleaning)
   - **สีเทา:** ปิดปรับปรุง (Maintenance)
5. ผู้ดูแลระบบสามารถคลิกเปลี่ยนสถานะห้องพักรายห้องได้ทันที

### 15.5 ตัวอย่าง View (Views/Admin/RoomManagement.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.Room>
@{
    ViewData["Title"] = "จัดการห้องพัก 50 ห้อง - Admin";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1">การบริหารจัดการห้องพัก 50 ห้อง (5 ชั้น)</h3>
            <p class="text-muted mb-0">ควบคุมความพร้อมของห้องพัก อัปเดตงานทำความสะอาด และสถานะการเข้าพัก</p>
        </div>
    </div>

    <!-- แถบเลือกชั้น 1 - 5 -->
    <ul class="nav nav-pills mb-4">
        <li class="nav-item"><a class="nav-link active" asp-action="RoomManagement">ทุกชั้น (50 ห้อง)</a></li>
        @for (int f = 1; f <= 5; f++)
        {
            <li class="nav-item"><a class="nav-link" asp-action="RoomManagement" asp-route-floor="@f">ชั้น @f</a></li>
        }
    </ul>

    <!-- กริดห้องพัก 50 ห้อง -->
    <div class="row g-3">
        @foreach (var room in Model)
        {
            var badgeClass = room.Status == "พร้อมใช้งาน" ? "border-success bg-success-subtle text-success" :
                            (room.Status == "มีผู้เข้าพัก" || room.Status == "ไม่ว่าง (มีผู้เข้าพัก)" ? "border-danger bg-danger-subtle text-danger" :
                            (room.Status == "ทำความสะอาด" ? "border-warning bg-warning-subtle text-warning-emphasis" : "border-secondary bg-light text-secondary"));
            <div class="col-xl-2 col-lg-3 col-md-4 col-sm-6">
                <div class="card p-3 border-2 @badgeClass rounded-4 shadow-sm h-100">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <h4 class="fw-bold mb-0">@room.RoomNumber</h4>
                        <span class="small">ชั้น @room.Floor</span>
                    </div>
                    <div class="small fw-semibold text-truncate mb-2">@room.RoomType?.Name</div>
                    <div class="mt-auto">
                        <form asp-action="UpdateRoomStatus" method="post">
                            <input type="hidden" name="roomId" value="@room.Id" />
                            <select name="status" class="form-select form-select-sm" onchange="this.form.submit()">
                                <option value="พร้อมใช้งาน" selected="@(room.Status == "พร้อมใช้งาน")">พร้อมใช้งาน</option>
                                <option value="มีผู้เข้าพัก" selected="@(room.Status.Contains("มีผู้เข้าพัก"))">มีผู้เข้าพัก</option>
                                <option value="ทำความสะอาด" selected="@(room.Status == "ทำความสะอาด")">ทำความสะอาด</option>
                                <option value="ปิดปรับปรุง" selected="@(room.Status == "ปิดปรับปรุง")">ปิดปรับปรุง</option>
                            </select>
                        </form>
                    </div>
                </div>
            </div>
        }
    </div>
</div>
```

### 15.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`rooms`:** ดำเนินการ **SELECT** ข้อมูลห้อง 50 ห้อง และ **UPDATE** ปรับเปลี่ยนสถานะห้อง

### 15.7 Output ของระบบ
หน้าจอแสดงผังห้องพัก 50 ห้องแบบ Grid Card แยกตามชั้น 1-5 พร้อมแถบสีสถานะชัดเจน สามารถคลิกปรับเปลี่ยนสถานะห้องได้สะดวกรวดเร็ว

---

## ฟังก์ชันที่ 16: การจัดการข้อมูลผู้ใช้งานและกำหนดสิทธิ์การใช้งาน (Admin User Management)

### 16.1 Model ที่ใช้
ระบบใช้ Entity Model `User`:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Member";
    public string? Department { get; set; }
    public string? Phone { get; set; }
    public string Status { get; set; } = "Active";
    public string? MembershipTier { get; set; } = "Silver";
    public int RewardPoints { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 16.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `UserList` [GET], `AddUser` [GET/POST]
- **พารามิเตอร์ที่รับเข้า:** `User user` (สำหรับ POST AddUser)

### 16.3 Controller Action Code
```csharp
// GET: Admin/UserList
public async Task<IActionResult> UserList()
{
    var users = await _context.Users
        .OrderBy(u => u.Role)
        .ThenBy(u => u.FullName)
        .ToListAsync();

    return View(users);
}

// GET: Admin/AddUser
[HttpGet]
public IActionResult AddUser()
{
    return View(new User());
}

// POST: Admin/AddUser
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AddUser(User user)
{
    if (await _context.Users.AnyAsync(u => u.Email == user.Email))
    {
        ModelState.AddModelError("Email", "อีเมลนี้มีผู้ใช้งานในระบบแล้ว");
        return View(user);
    }

    user.CreatedAt = DateTime.UtcNow;
    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    TempData["SuccessMessage"] = $"เพิ่มผู้ใช้งาน {user.FullName} ({user.Role}) สำเร็จ";
    return RedirectToAction(nameof(UserList));
}
```

### 16.4 ลำดับการทำงาน
1. ผู้ดูแลระบบเปิดเมนู "จัดการผู้ใช้งาน" (`/Admin/UserList`)
2. ระบบคิวรีรายชื่อผู้ใช้ทั้งหมดจากตาราง `users`
3. แสดงผลตารางรายชื่อ บทบาท แผนก สถานะบัญชี และแต้มสะสม
4. เมื่อคลิก "เพิ่มผู้ใช้งานใหม่" ระบบเปิดหน้าแบบฟอร์มกรอกข้อมูล สามารถเลือก Role ได้ครบทั้ง 8 บทบาท (Admin, Manager, FrontDesk, Housekeeping, Finance, Executive, Member)
5. เมื่อบันทึก ข้อมูลถูกตรวจสอบอีเมลซ้ำและจัดเก็บลงตาราง `users`

### 16.5 ตัวอย่าง View (Views/Admin/UserList.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.User>
@{
    ViewData["Title"] = "จัดการผู้ใช้งาน - Admin";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="fw-bold mb-0">รายชื่อผู้ใช้งานและบุคลากรทั้งหมด</h3>
        <a asp-action="AddUser" class="btn btn-primary"><i class="bi bi-person-plus me-1"></i>เพิ่มผู้ใช้งานใหม่</a>
    </div>

    <div class="card border-0 shadow-sm rounded-4 p-4">
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>ชื่อ-นามสกุล</th>
                        <th>อีเมล</th>
                        <th>บทบาท (Role)</th>
                        <th>แผนกงาน</th>
                        <th>เบอร์โทรศัพท์</th>
                        <th>สถานะบัญชี</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var u in Model)
                    {
                        <tr>
                            <td class="fw-bold">@u.FullName</td>
                            <td>@u.Email</td>
                            <td><span class="badge bg-primary">@u.Role</span></td>
                            <td>@(u.Department ?? "-")</td>
                            <td>@(u.Phone ?? "-")</td>
                            <td><span class="badge bg-success">@u.Status</span></td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 16.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`users`:** ดำเนินการ **SELECT** ดูรายชื่อ และ **INSERT** เพิ่มผู้ใช้ใหม่

### 16.7 Output ของระบบ
หน้าจอแสดงตารางรายชื่อบุคลากรและสิทธิ์การใช้งาน พร้อมปุ่มเพิ่มผู้ใช้งานใหม่รองรับครบทุกแผนก


---

## ฟังก์ชันที่ 17: การตรวจสอบและอนุมัติหลักฐานการชำระเงิน (Admin/Finance Payment Verification)

### 17.1 Model ที่ใช้
ระบบใช้ Entity Model `Payment` พร้อม Navigation Properties `Booking` และ `ApprovedByUser`:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class Payment
{
    public int Id { get; set; }
    public string PaymentCode { get; set; } = string.Empty;
    public int BookingId { get; set; }
    public virtual Booking? Booking { get; set; }
    public string PayerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? SlipImageUrl { get; set; }
    public string Status { get; set; } = "รอการตรวจสอบ"; // รอการตรวจสอบ, อนุมัติ, ปฏิเสธ
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByUserId { get; set; }
    public virtual User? ApprovedByUser { get; set; }
    public string? Notes { get; set; }
}
```

### 17.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `PaymentList` [GET], `UpdatePaymentStatus` [POST]
- **พารามิเตอร์ที่รับเข้า:** `int paymentId`, `string status` (สำหรับ POST)

### 17.3 Controller Action Code
```csharp
// GET: Admin/PaymentList
public async Task<IActionResult> PaymentList()
{
    var payments = await _context.Payments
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
    var payment = await _context.Payments
        .Include(p => p.Booking)
        .FirstOrDefaultAsync(p => p.Id == paymentId);

    if (payment != null)
    {
        payment.Status = status;

        if (status == "อนุมัติ")
        {
            payment.ApprovedAt = DateTime.UtcNow;
            if (payment.Booking != null)
            {
                payment.Booking.Status = "ยืนยันแล้ว";
                payment.Booking.UpdatedAt = DateTime.UtcNow;
            }
        }
        else if (status == "ปฏิเสธ")
        {
            if (payment.Booking != null)
            {
                payment.Booking.Status = "รอชำระเงิน";
                payment.Booking.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"อัปเดตสถานะการชำระเงิน {payment.PaymentCode} เป็น '{status}' สำเร็จ";
    }

    return RedirectToAction(nameof(PaymentList));
}
```

### 17.4 ลำดับการทำงาน
1. เจ้าหน้าที่ฝ่ายการเงิน (Finance) หรือ Admin เข้าสู่เมนู "ตรวจสอบการชำระเงิน" (`/Admin/PaymentList`)
2. Controller Action ดึงรายการธุรกรรมการเงินทั้งหมดจากตาราง `payments`
3. เจ้าหน้าที่ตรวจสอบความถูกต้องของภาพสลิป ยอดเงินที่โอน และรหัสการจอง
4. เมื่อกดปุ่ม "อนุมัติ" (Approve) ระบบจะอัปเดตสถานะในตาราง `payments` เป็น `'อนุมัติ'`, บันทึกเวลา `ApprovedAt` และส่งสัญญาณเปลี่ยนสถานะในตาราง `bookings` เป็น `'ยืนยันแล้ว'`
5. กรณีสลิปไม่ถูกต้อง หรือยอดเงินไม่ครบ เจ้าหน้าที่กด "ปฏิเสธ" (Reject) เพื่อให้ลูกค้าแนบหลักฐานใหม่

### 17.5 ตัวอย่าง View (Views/Admin/PaymentList.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.Payment>
@{
    ViewData["Title"] = "ตรวจสอบการชำระเงิน - Admin";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h3 class="fw-bold mb-0">รายการแจ้งชำระเงินและตรวจสอบสลิป</h3>
    </div>

    <div class="card border-0 shadow-sm rounded-4 p-4">
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>รหัสการชำระ</th>
                        <th>รหัสการจอง</th>
                        <th>ผู้ชำระเงิน</th>
                        <th>ยอดชำระ</th>
                        <th>ช่องทาง</th>
                        <th>วันเวลาโอน</th>
                        <th>หลักฐานสลิป</th>
                        <th>สถานะ</th>
                        <th>การอนุมัติ</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var p in Model)
                    {
                        <tr>
                            <td class="fw-bold text-primary">@p.PaymentCode</td>
                            <td>@(p.Booking?.BookingCode ?? "-")</td>
                            <td>@p.PayerName</td>
                            <td class="fw-bold text-success">฿@p.Amount.ToString("N0")</td>
                            <td><span class="badge bg-light text-dark">@p.PaymentMethod</span></td>
                            <td>@p.PaymentDate.ToString("dd/MM/yyyy HH:mm")</td>
                            <td>
                                @if (!string.IsNullOrEmpty(p.SlipImageUrl))
                                {
                                    <a href="@p.SlipImageUrl" target="_blank" class="btn btn-sm btn-outline-info">ดูสลิป</a>
                                }
                                else
                                {
                                    <span class="text-muted small">ไม่มีไฟล์แนบ</span>
                                }
                            </td>
                            <td>
                                <span class="badge @(p.Status == "อนุมัติ" ? "bg-success" : (p.Status == "รอการตรวจสอบ" ? "bg-warning text-dark" : "bg-danger"))">
                                    @p.Status
                                </span>
                            </td>
                            <td>
                                <form asp-action="UpdatePaymentStatus" method="post" class="d-inline">
                                    <input type="hidden" name="paymentId" value="@p.Id" />
                                    <input type="hidden" name="status" value="อนุมัติ" />
                                    <button type="submit" class="btn btn-sm btn-success me-1" @(p.Status == "อนุมัติ" ? "disabled" : "")>อนุมัติ</button>
                                </form>
                                <form asp-action="UpdatePaymentStatus" method="post" class="d-inline">
                                    <input type="hidden" name="paymentId" value="@p.Id" />
                                    <input type="hidden" name="status" value="ปฏิเสธ" />
                                    <button type="submit" class="btn btn-sm btn-danger" @(p.Status == "ปฏิเสธ" ? "disabled" : "")>ปฏิเสธ</button>
                                </form>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 17.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`payments`:** ดำเนินการ **SELECT** รายการสลิป และ **UPDATE** สถานะการอนุมัติ
- **`bookings`:** ดำเนินการ **UPDATE** ปรับเปลี่ยนสถานะการจองเป็นยืนยันแล้ว

### 17.7 Output ของระบบ
หน้าจอแสดงตารางรายการชำระเงิน ลิงก์เปิดดูสลิปโอนเงินขนาดใหญ่ และปุ่ม Action สำหรับอนุมัติ/ปฏิเสธแบบคลิกเดียว

---

## ฟังก์ชันที่ 18: รายงานสรุปทางการเงินและสถิติการเข้าพักรายเดือน (Financial & Occupancy Reports)

### 18.1 Model ที่ใช้
ระบบใช้ Entity Model `MonthlyReport`:

```csharp
namespace Suphitchaya_0301_L3.Models;

public class MonthlyReport
{
    public int Id { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalBookings { get; set; }
    public double OccupancyRate { get; set; }
    public decimal DeluxeRevenue { get; set; }
    public decimal FamilyRevenue { get; set; }
    public decimal SuiteRevenue { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 18.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `AdminController`
- **ชื่อ Action:** `Reports`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี

### 18.3 Controller Action Code
```csharp
// GET: Admin/Reports
public async Task<IActionResult> Reports()
{
    var reports = await _context.MonthlyReports
        .OrderByDescending(r => r.Year)
        .ThenByDescending(r => r.Month)
        .ToListAsync();

    ViewBag.TotalAnnualRevenue = reports.Sum(r => r.TotalRevenue);
    ViewBag.AverageOccupancy = reports.Any() ? reports.Average(r => r.OccupancyRate) : 0;

    return View(reports);
}
```

### 18.4 ลำดับการทำงาน
1. ผู้บริหารหรือ Admin เปิดเมนู "รายงานและสถิติ" (`/Admin/Reports`)
2. Controller Action ดึงข้อมูลสถิติย้อนหลังจากตาราง `monthly_reports`
3. คำนวณยอดรวมรายได้ทั้งปีและค่าเฉลี่ยอัตราการเข้าพัก (Average Occupancy Rate)
4. ส่งข้อมูลไปยัง View เพื่อแสดงกราฟแท่งแนวโน้มรายได้ และตารางรายงานเปรียบเทียบสัดส่วนรายได้แยกตามประเภทห้องพัก

### 18.5 ตัวอย่าง View (Views/Admin/Reports.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.MonthlyReport>
@{
    ViewData["Title"] = "รายงานและสถิติทางการเงิน - Admin";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <h3 class="fw-bold mb-4">รายงานสรุปผลประกอบการและสถิติการเข้าพัก</h3>

    <div class="row g-3 mb-4">
        <div class="col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-primary text-white">
                <span class="text-white-50">รายได้รวมประจำปี</span>
                <h2 class="fw-bold mt-1">฿@(((decimal)ViewBag.TotalAnnualRevenue).ToString("N0"))</h2>
            </div>
        </div>
        <div class="col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-success text-white">
                <span class="text-white-50">อัตราการเข้าพักเฉลี่ย (Occupancy Rate)</span>
                <h2 class="fw-bold mt-1">@(((double)ViewBag.AverageOccupancy).ToString("F1"))%</h2>
            </div>
        </div>
    </div>

    <div class="card border-0 shadow-sm rounded-4 p-4">
        <h5 class="fw-bold mb-3">สรุปรายได้และสถิติรายเดือน (2026)</h5>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>เดือน/ปี</th>
                        <th>ยอดการจอง</th>
                        <th>อัตราการเข้าพัก (%)</th>
                        <th>Deluxe Sea View</th>
                        <th>Family Room</th>
                        <th>Grand Horizon Suite</th>
                        <th>รายได้รวมสุทธิ</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var r in Model)
                    {
                        <tr>
                            <td class="fw-bold">@r.Month/@r.Year</td>
                            <td>@r.TotalBookings รายการ</td>
                            <td><span class="badge bg-info">@r.OccupancyRate%</span></td>
                            <td>฿@r.DeluxeRevenue.ToString("N0")</td>
                            <td>฿@r.FamilyRevenue.ToString("N0")</td>
                            <td>฿@r.SuiteRevenue.ToString("N0")</td>
                            <td class="fw-bold text-success">฿@r.TotalRevenue.ToString("N0")</td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 18.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`monthly_reports`:** ดำเนินการ **SELECT** ดึงข้อมูลสถิติรายได้และอัตราการเข้าพัก

### 18.7 Output ของระบบ
หน้าจอแสดงรายงานภาพรวมทางการเงิน การ์ดสรุปยอดรายได้ และตารางเปรียบเทียบสัดส่วนรายได้แยกตามประเภทห้อง 3 รูปแบบ

---

## ฟังก์ชันที่ 19: แดชบอร์ดและแผนผังห้องพักสำหรับพนักงานต้อนรับ (Front Desk Interactive Floor Plan)

### 19.1 ViewModel ที่ใช้
```csharp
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
```

### 19.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `FrontDeskController`
- **ชื่อ Action:** `Index`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี

### 19.3 Controller Action Code
```csharp
// GET: FrontDesk/Index
public async Task<IActionResult> Index()
{
    var viewModel = new FrontDeskViewModel
    {
        CheckInTodayCount = await _context.Bookings.CountAsync(b => b.Status == "ยืนยันแล้ว"),
        AvailableRoomsCount = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน"),
        Rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.RoomNumber)
            .ToListAsync()
    };

    return View(viewModel);
}
```

### 19.4 ลำดับการทำงาน
1. พนักงานต้อนรับ (Front Desk) ล็อกอินเข้าสู่ระบบ จะถูก Role Routing ส่งมายัง `/FrontDesk`
2. Controller Action นับจำนวนรายการที่รอเช็คอินวันนี้ และจำนวนห้องว่าง
3. ดึงข้อมูลห้องพัก 50 ห้อง เรียงตามชั้น 1 ถึง 5 และหมายเลขห้อง
4. แสดงผลเป็น **Interactive Floor Grid**:
   - แผนกต้อนรับคลิกที่ห้องพักเพื่อดูสถานะ และเปลี่ยนเป็น "เช็คอินเข้าพัก" หรือ "เช็คเอาต์คืนห้อง"
   - เมื่อกดเช็คเอาต์ สถานะห้องจะเปลี่ยนเป็น "ทำความสะอาด" และแจ้งเตือนไปยังแผนกแม่บ้านทันที

### 19.5 ตัวอย่าง View (Views/FrontDesk/Index.cshtml)
```html
@model Suphitchaya_0301_L3.Viewmodels.FrontDeskViewModel
@{
    ViewData["Title"] = "แผนกต้อนรับส่วนหน้า - GRAND HORIZON";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1">ผังสถานะห้องพักแผนกต้อนรับส่วนหน้า (Front Desk)</h3>
            <p class="text-muted mb-0">ระบบติดตามสถานะห้องพัก 50 ห้อง และบริการเช็คอิน-เช็คเอาต์แบบเรียลไทม์</p>
        </div>
        <div class="d-flex gap-2">
            <span class="badge bg-success py-2 px-3 fs-6">พร้อมใช้งาน @Model.AvailableRoomsCount ห้อง</span>
            <span class="badge bg-primary py-2 px-3 fs-6">รอเช็คอิน @Model.CheckInTodayCount รายการ</span>
        </div>
    </div>

    <!-- แผงผังห้องพัก 5 ชั้น -->
    @for (int floor = 5; floor >= 1; floor--)
    {
        <div class="card border-0 shadow-sm rounded-4 p-4 mb-3">
            <h5 class="fw-bold mb-3 border-bottom pb-2"><i class="bi bi-layers text-primary me-2"></i>ชั้น @floor</h5>
            <div class="row g-2">
                @foreach (var room in Model.Rooms.Where(r => r.Floor == floor))
                {
                    var colorClass = room.Status == "พร้อมใช้งาน" ? "btn-outline-success" :
                                    (room.Status.Contains("มีผู้เข้าพัก") ? "btn-danger text-white" :
                                    (room.Status == "ทำความสะอาด" ? "btn-warning text-dark" : "btn-secondary text-white"));
                    <div class="col-md-auto">
                        <button class="btn @colorClass p-3 rounded-3 text-center" style="min-width: 100px;">
                            <div class="fw-bold fs-5">@room.RoomNumber</div>
                            <small class="d-block text-truncate" style="max-width: 90px;">@room.Status</small>
                        </button>
                    </div>
                }
            </div>
        </div>
    }
</div>
```

### 19.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`rooms`:** ดำเนินการ **SELECT** ข้อมูลห้อง 50 ห้อง
- **`bookings`:** ดำเนินการ **SELECT** นับจำนวนคิวเช็คอิน

### 19.7 Output ของระบบ
หน้าจอแสดงผังห้องพักแบบ Interactive แยกตามชั้น 1-5 ด้วยปุ่มสีตามสถานะ เพื่อให้พนักงานต้อนรับบริหารจัดการผู้เข้าพักได้อย่างรวดเร็ว

---

## ฟังก์ชันที่ 20: บอร์ดปฏิบัติการและอัปเดตสถานะทำความสะอาดสำหรับแม่บ้าน (Housekeeping Operations Board)

### 20.1 Model ที่ใช้
ระบบใช้ Entity Model `Room` พร้อมตัวกรองตามชั้นและสถานะ

### 20.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `HousekeepingController`
- **ชื่อ Action:** `Index` [GET], `UpdateStatus` [POST]
- **พารามิเตอร์ที่รับเข้า:** `int? floor`, `string? status` (สำหรับ GET) และ `int roomId`, `string status` (สำหรับ POST)

### 20.3 Controller Action Code
```csharp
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

    ViewBag.Floor = floor;
    ViewBag.Status = status;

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
        TempData["SuccessMessage"] = $"อัปเดตห้อง {room.RoomNumber} เป็น '{status}' สำเร็จ";
    }

    return RedirectToAction(nameof(Index));
}
```

### 20.4 ลำดับการทำงาน
1. พนักงานแม่บ้านหรือหัวหน้าแม่บ้าน (Housekeeping) เข้าสู่ระบบ
2. ระบบเปิดหน้ากระดานงานแม่บ้าน แสดงห้องพักที่ต้องทำความสะอาด
3. แม่บ้านเลือกดูเฉพาะชั้นที่ตนเองรับผิดชอบ (ชั้น 1-5)
4. เมื่อทำความสะอาดและตรวจสอบสิ่งอำนวยความสะดวกเรียบร้อย แม่บ้านกดปุ่ม "ทำความสะอาดเรียบร้อย" (Mark as Clean)
5. สถานะห้องถูกอัปเดตเป็น `'พร้อมใช้งาน'` และส่งผลไปยังผัง Front Desk ทันที

### 20.5 ตัวอย่าง View (Views/Housekeeping/Index.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.Room>
@{
    ViewData["Title"] = "แผนกแม่บ้าน (Housekeeping) - GRAND HORIZON";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1">บอร์ดปฏิบัติการแผนกแม่บ้าน (Housekeeping Operations)</h3>
            <p class="text-muted mb-0">ตรวจสอบห้องพัก รอทำความสะอาด ตรวจรับห้อง และส่งมอบห้องพร้อมใช้</p>
        </div>
    </div>

    <!-- ตัวกรองงานทำความสะอาด -->
    <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
        <form method="get" class="row g-3">
            <div class="col-md-4">
                <label class="form-label fw-semibold">เลือกชั้นที่ต้องการดู</label>
                <select name="floor" class="form-select" onchange="this.form.submit()">
                    <option value="">ทุกชั้น</option>
                    @for (int f = 1; f <= 5; f++)
                    {
                        <option value="@f" selected="@(ViewBag.Floor == f)">ชั้น @f</option>
                    }
                </select>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold">สถานะงาน</label>
                <select name="status" class="form-select" onchange="this.form.submit()">
                    <option value="ทั้งหมด">ทั้งหมด</option>
                    <option value="ทำความสะอาด" selected="@(ViewBag.Status == "ทำความสะอาด")">รอทำความสะอาด</option>
                    <option value="พร้อมใช้งาน" selected="@(ViewBag.Status == "พร้อมใช้งาน")">สะอาดพร้อมใช้งาน</option>
                </select>
            </div>
        </form>
    </div>

    <!-- การ์ดงานแม่บ้าน -->
    <div class="row g-3">
        @foreach (var room in Model)
        {
            <div class="col-lg-3 col-md-4 col-sm-6">
                <div class="card p-3 border-0 shadow-sm rounded-4 text-center">
                    <h3 class="fw-bold text-dark mb-1">ห้อง @room.RoomNumber</h3>
                    <div class="text-muted small mb-2">@room.RoomType?.Name (ชั้น @room.Floor)</div>
                    <span class="badge @(room.Status == "พร้อมใช้งาน" ? "bg-success" : (room.Status == "ทำความสะอาด" ? "bg-warning text-dark" : "bg-danger")) py-2 px-3 mb-3">
                        @room.Status
                    </span>
                    <form asp-action="UpdateStatus" method="post">
                        <input type="hidden" name="roomId" value="@room.Id" />
                        @if (room.Status == "ทำความสะอาด")
                        {
                            <input type="hidden" name="status" value="พร้อมใช้งาน" />
                            <button type="submit" class="btn btn-success w-100"><i class="bi bi-check2-circle me-1"></i>ส่งมอบห้องพร้อมใช้</button>
                        }
                        else
                        {
                            <input type="hidden" name="status" value="ทำความสะอาด" />
                            <button type="submit" class="btn btn-outline-warning w-100 text-dark"><i class="bi bi-arrow-repeat me-1"></i>ตั้งรอทำความสะอาด</button>
                        }
                    </form>
                </div>
            </div>
        }
    </div>
</div>
```

### 20.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`rooms`:** ดำเนินการ **SELECT** รายการห้อง และ **UPDATE** สถานะการทำความสะอาด

### 20.7 Output ของระบบ
บอร์ดจัดการงานแม่บ้านแบบ Mobile-Friendly มีปุ่มกดอัปเดตห้องสะอาดพร้อมใช้งานได้ทันใจ

---

## ฟังก์ชันที่ 21: แดชบอร์ดผู้จัดการโรงแรมและปรับราคาห้องพัก (Manager Overview & Room Pricing)

### 21.1 Model ที่ใช้
ระบบใช้ Entity Model `RoomType` ร่วมกับค่าสรุปใน `ViewBag`

### 21.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `ManagerController`
- **ชื่อ Action:** `Index` [GET], `Room` [GET]
- **พารามิเตอร์ที่รับเข้า:** ไม่มี

### 21.3 Controller Action Code
```csharp
// GET: Manager/Index
public async Task<IActionResult> Index()
{
    ViewBag.TotalRooms = await _context.Rooms.CountAsync();
    ViewBag.AvailableRooms = await _context.Rooms.CountAsync(r => r.Status == "พร้อมใช้งาน");
    ViewBag.OccupiedRooms = await _context.Rooms.CountAsync(r => r.Status == "ไม่ว่าง (มีผู้เข้าพัก)");
    ViewBag.CleaningRooms = await _context.Rooms.CountAsync(r => r.Status.Contains("ทำความสะอาด"));
    ViewBag.TotalBookings = await _context.Bookings.CountAsync();
    ViewBag.ConfirmedBookings = await _context.Bookings.CountAsync(b => b.Status == "ยืนยันแล้ว");
    ViewBag.TotalRevenue = await _context.Payments.Where(p => p.Status == "อนุมัติ").SumAsync(p => (decimal?)p.Amount) ?? 0m;

    var roomTypes = await _context.RoomTypes
        .Include(rt => rt.Rooms)
        .Include(rt => rt.Bookings)
        .OrderBy(rt => rt.BasePrice)
        .ToListAsync();

    return View(roomTypes);
}

// GET: Manager/Room
public async Task<IActionResult> Room()
{
    var roomTypes = await _context.RoomTypes
        .Include(rt => rt.Rooms)
        .OrderBy(rt => rt.BasePrice)
        .ToListAsync();

    return View(roomTypes);
}
```

### 21.4 ลำดับการทำงาน
1. ผู้จัดการโรงแรม (Hotel Manager) ล็อกอินเข้าสู่ระบบ
2. `ManagerController.Index` ประมวลผลดัชนีชี้วัดรอบด้าน: จำนวนห้องว่าง, ห้องที่มีแขกพัก, ห้องที่กำลังทำความสะอาด, ยอดจองรวม และยอดรายได้
3. แสดงผลตารางประเภทห้องพัก พร้อมเครื่องมือควบคุมราคาต่อคืนและสถานะเปิดขาย
4. ผู้จัดการสามารถสั่งเปิด/ปิดปรับปรุงประเภทห้องพัก หรือปรับระดับราคามาตรฐานให้สอดคล้องกับนโยบายของโรงแรม

### 21.5 ตัวอย่าง View (Views/Manager/Index.cshtml)
```html
@model IEnumerable<Suphitchaya_0301_L3.Models.RoomType>
@{
    ViewData["Title"] = "แดชบอร์ดผู้จัดการโรงแรม (Manager) - GRAND HORIZON";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <h3 class="fw-bold mb-4">แดชบอร์ดผู้จัดการโรงแรม (Hotel Manager Suite)</h3>

    <!-- สถิติภาพรวม 4 มิติ -->
    <div class="row g-3 mb-4">
        <div class="col-md-3">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-primary text-white">
                <span class="small text-white-50">รายได้สุทธิสะสม</span>
                <h3 class="fw-bold mt-1">฿@(((decimal)ViewBag.TotalRevenue).ToString("N0"))</h3>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-success text-white">
                <span class="small text-white-50">ห้องพร้อมใช้งาน</span>
                <h3 class="fw-bold mt-1">@ViewBag.AvailableRooms / @ViewBag.TotalRooms ห้อง</h3>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-danger text-white">
                <span class="small text-white-50">มีผู้เข้าพักในขณะนี้</span>
                <h3 class="fw-bold mt-1">@ViewBag.OccupiedRooms ห้อง</h3>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card p-3 border-0 shadow-sm rounded-4 bg-warning text-dark">
                <span class="small">อยู่ระหว่างทำความสะอาด</span>
                <h3 class="fw-bold mt-1">@ViewBag.CleaningRooms ห้อง</h3>
            </div>
        </div>
    </div>

    <!-- ตารางควบคุมราคาห้องพัก -->
    <div class="card border-0 shadow-sm rounded-4 p-4">
        <h5 class="fw-bold mb-3">ภาพรวมประเภทห้องพักและการกำหนดราคามาตรฐาน</h5>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>ชื่อประเภทห้อง</th>
                        <th>ราคามาตรฐาน / คืน</th>
                        <th>จำนวนห้องทั้งหมด</th>
                        <th>ผู้เข้าพักสูงสุด</th>
                        <th>สถานะการเปิดขาย</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var rt in Model)
                    {
                        <tr>
                            <td class="fw-bold">@rt.Name</td>
                            <td class="fw-bold text-primary">฿@rt.BasePrice.ToString("N0")</td>
                            <td>@rt.Rooms.Count ห้อง</td>
                            <td>@rt.MaxGuests ท่าน</td>
                            <td><span class="badge bg-success">@rt.Status</span></td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 21.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`room_types`:** ดำเนินการ **SELECT** ดูราคาและประเภทห้อง
- **`rooms`:** ดำเนินการ **SELECT** นับสถานะห้อง
- **`payments`:** ดำเนินการ **SELECT** รวมยอดรายได้

### 21.7 Output ของระบบ
หน้าจอแดชบอร์ดภาพรวมของผู้จัดการ แสดงสถานะการปฏิบัติการของทุกแผนกพร้อมตารางควบคุมราคาห้องพัก

---

## ฟังก์ชันที่ 22: แดชบอร์ดบอร์ดบริหารระดับสูงและตัวชี้วัดธุรกิจ (Executive Boardroom KPI Dashboard)

### 22.1 ViewModel ที่ใช้
```csharp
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
```

### 22.2 การทำงานอยู่ใน Controller Action ที่ใช้
- **ชื่อ Controller:** `ExecutiveController`
- **ชื่อ Action:** `Index`
- **HTTP Method:** `GET`
- **พารามิเตอร์ที่รับเข้า:** ไม่มี

### 22.3 Controller Action Code
```csharp
// GET: Executive/Index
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

    var monthlyReports = await _context.MonthlyReports
        .OrderByDescending(r => r.Year)
        .ThenByDescending(r => r.Month)
        .ToListAsync();

    var currentMonth = DateTime.UtcNow.Month;
    var currentYear = DateTime.UtcNow.Year;
    var monthlyRevenue = await _context.Payments
        .Where(p => p.Status == "อนุมัติ" && p.PaymentDate.Month == currentMonth && p.PaymentDate.Year == currentYear)
        .SumAsync(p => (decimal?)p.Amount) ?? 0m;

    var roomTypes = await _context.RoomTypes
        .Include(rt => rt.Rooms)
        .Include(rt => rt.Bookings)
        .ToListAsync();

    var summaries = roomTypes.Select(rt => new RoomTypeRevenueSummary
    {
        RoomTypeName = rt.Name,
        PricePerNight = rt.BasePrice,
        TotalRooms = rt.Rooms.Count,
        TotalBookings = rt.Bookings.Count,
        TotalRevenue = rt.Bookings.Where(b => b.Status != "ยกเลิก").Sum(b => b.TotalAmount)
    }).ToList();

    var viewModel = new ExecutiveViewModel
    {
        TotalRevenue = totalRevenue,
        MonthlyRevenue = monthlyRevenue,
        TotalBookings = totalBookings,
        TotalRooms = totalRooms,
        OccupiedRooms = occupiedRooms,
        AvailableRooms = availableRooms,
        OccupancyRate = occupancyRate,
        AverageDailyRate = adr,
        MonthlyReports = monthlyReports,
        RoomTypeSummaries = summaries,
        RecentBookings = await _context.Bookings.Include(b => b.RoomType).OrderByDescending(b => b.CreatedAt).Take(5).ToListAsync()
    };

    return View(viewModel);
}
```

### 22.4 ลำดับการทำงาน
1. ผู้บริหารระดับสูงหรือเจ้าของกิจการ (Executive / Owner) เข้าสู่ระบบ
2. `ExecutiveController.Index` คำนวณตัวชี้วัดความสำเร็จทางธุรกิจระดับสากล:
   - **Total Revenue:** รายได้รวมทั้งหมดจากการชำระเงินที่อนุมัติแล้ว
   - **Occupancy Rate (%):** สัดส่วนการใช้ห้องพักจริงเทียบกับความจุห้องทั้งหมด 50 ห้อง
   - **ADR (Average Daily Rate):** อัตราค่าห้องพักเฉลี่ยต่อการจอง
3. สรุปรายได้แยกตามประเภทห้องพัก (Room Type Revenue Summary)
4. ส่งผลลัพธ์ผ่าน `ExecutiveViewModel` สู่หน้าจอ Executive Boardroom สไตล์หรูหรา

### 22.5 ตัวอย่าง View (Views/Executive/Index.cshtml)
```html
@model Suphitchaya_0301_L3.Viewmodels.ExecutiveViewModel
@{
    ViewData["Title"] = "บอร์ดบริหารระดับสูง (Executive Boardroom) - GRAND HORIZON";
    Layout = "_AdminLayout";
}

<div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h3 class="fw-bold mb-1"><i class="bi bi-crown text-warning me-2"></i>Executive Boardroom Dashboard</h3>
            <p class="text-muted mb-0">ระบบวิเคราะห์ตัวชี้วัดความสำเร็จทางธุรกิจและผลตอบแทนเชิงกลยุทธ์ (Strategic KPIs)</p>
        </div>
    </div>

    <!-- บอร์ดการ์ดตัวชี้วัดระดับสูง 4 ใบ -->
    <div class="row g-3 mb-4">
        <div class="col-xl-3 col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-gradient text-white" style="background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);">
                <span class="text-white-50">รายได้รวมสุทธิ (Total Revenue)</span>
                <h2 class="fw-bold mt-2 mb-0">฿@Model.TotalRevenue.ToString("N0")</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-gradient text-white" style="background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);">
                <span class="text-white-50">อัตราการครองเตียง (Occupancy Rate)</span>
                <h2 class="fw-bold mt-2 mb-0">@Model.OccupancyRate.ToString("F1")%</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-gradient text-white" style="background: linear-gradient(135deg, #f2994a 0%, #f2c94c 100%);">
                <span class="text-white-50">ราคาเฉลี่ยต่อห้อง (ADR)</span>
                <h2 class="fw-bold mt-2 mb-0">฿@Model.AverageDailyRate.ToString("N0")</h2>
            </div>
        </div>
        <div class="col-xl-3 col-md-6">
            <div class="card p-4 border-0 shadow-sm rounded-4 bg-gradient text-white" style="background: linear-gradient(135deg, #8e2de2 0%, #4a00e0 100%);">
                <span class="text-white-50">ยอดจองสะสมทั้งหมด</span>
                <h2 class="fw-bold mt-2 mb-0">@Model.TotalBookings รายการ</h2>
            </div>
        </div>
    </div>

    <!-- สรุปผลการสร้างรายได้แยกตามประเภทห้องพัก -->
    <div class="card border-0 shadow-sm rounded-4 p-4">
        <h5 class="fw-bold mb-3">สัดส่วนการสร้างรายได้ตามประเภทห้องพัก (Revenue Contribution)</h5>
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                    <tr>
                        <th>ประเภทห้องพัก</th>
                        <th>ราคาต่อคืน</th>
                        <th>จำนวนห้อง</th>
                        <th>จำนวนการจอง</th>
                        <th>รายได้รวมที่สร้างได้</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var s in Model.RoomTypeSummaries)
                    {
                        <tr>
                            <td class="fw-bold">@s.RoomTypeName</td>
                            <td>฿@s.PricePerNight.ToString("N0")</td>
                            <td>@s.TotalRooms ห้อง</td>
                            <td>@s.TotalBookings ครั้ง</td>
                            <td class="fw-bold text-success">฿@s.TotalRevenue.ToString("N0")</td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### 22.6 ตารางฐานข้อมูลที่เกี่ยวข้อง
- **`payments`:** ดำเนินการ **SELECT** รวมยอดรายได้
- **`rooms`:** ดำเนินการ **SELECT** คำนวณอัตราการครองเตียง
- **`bookings`:** ดำเนินการ **SELECT** คำนวณ ADR และจำนวนการจอง
- **`monthly_reports`:** ดำเนินการ **SELECT** สถิติรายได้

### 22.7 Output ของระบบ
หน้าจอแสดงแดชบอร์ดระดับผู้บริหาร ดีไซน์การ์ดสี Gradient สวยงาม แสดงตัวชี้วัด Total Revenue, Occupancy Rate, ADR และตารางสัดส่วนรายได้ตามประเภทห้องพัก

---

<div style="page-break-after: always;"></div>

# ส่วนที่ 6: สรุปผลการพัฒนาระบบและแนวทางการต่อยอด (Conclusion & Future Work)

## 6.1 สรุปผลการพัฒนาระบบ
โครงการพัฒนา **GRAND HORIZON Hotel & Resort Reservation System** สำหรับรายวิชา **CSI402 การเชื่อมต่อโปรแกรมส่วนหน้ากับโปรแกรมส่วนหลัง** ประสบความสำเร็จตามวัตถุประสงค์ทุกประการ โดยสามารถสรุปความสำเร็จได้ดังนี้:

1. **การเชื่อมต่อระหว่าง Frontend และ Backend อย่างสมบูรณ์แบบ:** สถาปัตยกรรม ASP.NET Core MVC ทำหน้าที่ประมวลผลคำขอ (Request) จากหน้าเว็บ Razor Views ส่งผ่าน Controller และเชื่อมต่อไปยังระบบฐานข้อมูล MySQL (`grandhorizondb`) ผ่าน Entity Framework Core ได้อย่างมีเสถียรภาพ รวดเร็ว และปลอดภัย
2. **การรองรับบทบาทผู้ใช้งานครบถ้วน 8 บทบาท:** ระบบสามารถจำแนกสิทธิ์และนำส่งผู้ใช้งานไปยังหน้าจอเฉพาะทางของแต่ละแผนก (Role-Based Routing) ทั้งลูกค้า, แผนกต้อนรับ, แผนกแม่บ้าน, แผนกการเงิน, ผู้จัดการ, ผู้บริหาร และผู้ดูแลระบบ
3. **การแก้ไขปัญหาในอุตสาหกรรมโรงแรมจริง:** ระบบช่วยแก้ปัญหา Overbooking ด้วยการจัดสรรห้องพักรายห้องและการล็อกสถานะห้องอัตโนมัติ มีระบบออกใบยืนยันการจอง E-Voucher ทันที และระบบตรวจสอบสลิปโอนเงินที่มีความรัดกุม

## 6.2 ปัญหาและอุปสรรคที่พบระหว่างการพัฒนา
1. **การจัดการความพร้อมกันของห้องพัก (Concurrency):** กรณีมีผู้จองห้องพักประเภทเดียวกันในเวลาใกล้เคียงกัน ได้รับการแก้ไขโดยการใช้ Transaction และอัปเดตสถานะห้องในตาราง `rooms` ทันทีที่มีการบันทึกการจอง
2. **ความสอดคล้องของพอร์ตฐานข้อมูล:** เนื่องจากเครื่องพัฒนาใช้ MySQL Server บนพอร์ต `3307` จึงได้กำหนดค่า Connection String ใน `appsettings.json` และ `DbInitializer` ให้เชื่อมต่อผ่านพอร์ต 3307 พร้อมสร้างฐานข้อมูล `grandhorizondb` ให้เป็นมาตรฐานเดียวกัน

## 6.3 แนวทางการพัฒนาต่อยอดในอนาคต (Future Enhancements)
1. **ระบบชำระเงินอัตโนมัติผ่าน Payment Gateway:** พัฒนาการเชื่อมต่อกับ Payment Gateway เช่น Omise, Stripe หรือ 2C2P เพื่อให้ระบบตรวจสอบยอดเงินโอนและออกใบเสร็จแบบอัตโนมัติ 100% โดยไม่ต้องรอเจ้าหน้าที่การเงินกดอนุมัติ
2. **ระบบแจ้งเตือนผ่าน LINE Notify และ SMS:** ส่งข้อความแจ้งเตือนสถานะการจอง ใบ E-Voucher และเวลาเช็คอินไปยัง LINE ของผู้เข้าพักโดยตรง
3. **ระบบสแกนคีย์การ์ดผ่าน Smart Door Lock:** เชื่อมต่อระบบผังห้องพักของแผนกต้อนรับเข้ากับระบบกลอนประตูดิจิทัล เพื่ออำนวยความสะดวกในการเช็คอินแบบ Self Service Kiosk
