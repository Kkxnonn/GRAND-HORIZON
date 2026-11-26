using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suphitchaya_0301_L3.Models;

[Table("bookings")]
public class Booking
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string BookingCode { get; set; } = string.Empty; // เช่น "#BK-8492", "#GH-2026-8901"

    public int? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }

    public int? RoomId { get; set; }

    [ForeignKey(nameof(RoomId))]
    public virtual Room? Room { get; set; }

    [Required]
    public int RoomTypeId { get; set; }

    [ForeignKey(nameof(RoomTypeId))]
    public virtual RoomType? RoomType { get; set; }

    [Required]
    [StringLength(150)]
    public string GuestName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string GuestEmail { get; set; } = string.Empty;

    [StringLength(50)]
    public string? GuestPhone { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public int NumberOfNights { get; set; } = 1;

    public int NumberOfGuests { get; set; } = 1;

    public bool BreakfastIncluded { get; set; } = false;

    public string? SpecialRequests { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "รอชำระเงิน"; // รอชำระเงิน, ยืนยันแล้ว, เข้าพักเรียบร้อยแล้ว, ยกเลิก

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
