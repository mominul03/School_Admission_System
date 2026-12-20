namespace SchoolAdmission.API.Models;

public class SchoolClass
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public int TotalSeats { get; set; }

    private int GetEnrolledStudents()
    {
        // Placeholder implementation - replace with actual logic
        return 0;
    }

    public int AvailableSeats => TotalSeats - GetEnrolledStudents();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}