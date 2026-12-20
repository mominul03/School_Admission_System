using System.ComponentModel.DataAnnotations;

namespace SchoolAdmission.API.DTOs.Classes;

public class CreateClassRequest : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int TotalSeats { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Trim().Length < 2)
        {
            yield return new ValidationResult(
                "Class name must contain at least 2 characters.",
                new[] { nameof(Name) }
            );
        }
    }
}