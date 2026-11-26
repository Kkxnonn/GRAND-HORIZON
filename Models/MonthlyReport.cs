using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suphitchaya_0301_L3.Models;

[Table("monthly_reports")]
public class MonthlyReport
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int Year { get; set; } = 2026;

    public int Month { get; set; } = 6;

    [Required]
    [StringLength(50)]
    public string MonthName { get; set; } = string.Empty; // เช่น "มิถุนายน 2026", "พฤษภาคม 2026"

    public int TotalBookings { get; set; } = 0;

    [Column(TypeName = "decimal(12,2)")]
    public decimal TotalRevenue { get; set; } = 0;

    [Column(TypeName = "decimal(5,2)")]
    public decimal AverageOccupancyRate { get; set; } = 0; // เช่น 78.50

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "ปิดรอบแล้ว"; // ปิดรอบแล้ว, กำลังดำเนินการ

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
