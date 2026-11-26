using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suphitchaya_0301_L3.Models;

[Table("payments")]
public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentCode { get; set; } = string.Empty; // เช่น "#PAY-301"

    [Required]
    public int BookingId { get; set; }

    [ForeignKey(nameof(BookingId))]
    public virtual Booking? Booking { get; set; }

    [Required]
    [StringLength(150)]
    public string PayerName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = "Bank Transfer"; // Bank Transfer, Credit Card, PromptPay, Cash

    [StringLength(500)]
    public string? SlipImageUrl { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "รอตรวจสอบ"; // รอตรวจสอบ, อนุมัติ, ปฏิเสธ

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public DateTime? ApprovedAt { get; set; }

    public int? ApprovedByUserId { get; set; }

    [ForeignKey(nameof(ApprovedByUserId))]
    public virtual User? ApprovedByUser { get; set; }

    public string? Notes { get; set; }
}
