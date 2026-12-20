using System.ComponentModel.DataAnnotations;

namespace SchoolAdmission.API.Models;

public class AdmissionHold
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClassId { get; set; }

    [Required]
    [MaxLength(100)]
    public string StudentId { get; set; } = string.Empty;

    public HoldStatus Status { get; set; } = HoldStatus.HELD;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; }

    public SchoolClass? SchoolClass { get; set; }
}
