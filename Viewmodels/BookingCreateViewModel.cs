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
        public string PaymentMethod { get; set; } = "พร้อมเพย์ QR"; // พร้อมเพย์ QR, บัตรเครดิต, โอนเงินผ่านธนาคาร

        public decimal TotalAmount { get; set; }

        // รายการตัวเลือกสำหรับ Dropdown
        public List<RoomType> AvailableRoomTypes { get; set; } = new List<RoomType>();
        public List<Room> AvailableRooms { get; set; } = new List<Room>();
    }
}
