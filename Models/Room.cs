using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suphitchaya_0301_L3.Models;

[Table("rooms")]
public class Room
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string RoomNumber { get; set; } = string.Empty; // เช่น "101", "202", "301", "302", "303", "501"

    public int Floor { get; set; } = 1;

    [Required]
    public int RoomTypeId { get; set; }

    [ForeignKey(nameof(RoomTypeId))]
    public virtual RoomType? RoomType { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerNight { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "พร้อมใช้งาน"; // พร้อมใช้งาน, มีผู้เข้าพัก, ทำความสะอาด, ปิดปรับปรุง

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
