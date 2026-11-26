using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suphitchaya_0301_L3.Models;

[Table("room_types")]
public class RoomType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty; // เช่น Deluxe Ocean View, Superior Suite, Superior Garden, Family Room, Grand Horizon Suite

    public string? Description { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal BasePrice { get; set; }

    [StringLength(50)]
    public string? Size { get; set; } // เช่น "35 ตารางเมตร"

    [StringLength(100)]
    public string? BedType { get; set; } // เช่น "King Size Bed", "1 King Bed + 2 Single Beds"

    public int MaxGuests { get; set; } = 2;

    [StringLength(100)]
    public string? ViewType { get; set; } // เช่น "Sea View", "Garden View", "Panoramic View"

    public int TotalRooms { get; set; } = 0;

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "เปิดขาย"; // เปิดขาย, ปิดปรับปรุง

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
