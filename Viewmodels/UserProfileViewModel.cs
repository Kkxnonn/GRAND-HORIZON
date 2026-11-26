using System;
using System.ComponentModel.DataAnnotations;

namespace Suphitchaya_0301_L3.Viewmodels
{
    public class UserProfileViewModel
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณากรอกชื่อ-นามสกุล")]
        [StringLength(150, ErrorMessage = "ชื่อ-นามสกุลต้องไม่เกิน 150 ตัวอักษร")]
        [Display(Name = "ชื่อ-นามสกุล")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณากรอกอีเมล")]
        [EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
        [Display(Name = "อีเมล")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "รูปแบบเบอร์โทรศัพท์ไม่ถูกต้อง")]
        [Display(Name = "เบอร์โทรศัพท์")]
        public string? Phone { get; set; }

        public string Role { get; set; } = "Member";
        public string? Department { get; set; }
        public string MembershipTier { get; set; } = "Silver";
        public int RewardPoints { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int TotalBookings { get; set; } = 0;

        // เปลี่ยนรหัสผ่าน (ถ้าต้องการ)
        [DataType(DataType.Password)]
        [Display(Name = "รหัสผ่านใหม่ (หากต้องการเปลี่ยน)")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "รหัสผ่านต้องมีความยาวอย่างน้อย 6 ตัวอักษร")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "ยืนยันรหัสผ่านใหม่")]
        [Compare("NewPassword", ErrorMessage = "รหัสผ่านและรหัสผ่านยืนยันไม่ตรงกัน")]
        public string? ConfirmNewPassword { get; set; }
    }
}
