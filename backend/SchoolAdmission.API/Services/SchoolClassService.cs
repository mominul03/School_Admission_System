using Microsoft.EntityFrameworkCore;
using SchoolAdmission.API.Data;
using SchoolAdmission.API.DTOs.Classes;
using SchoolAdmission.API.Models;
using SchoolAdmission.API.Services.Interfaces;

namespace SchoolAdmission.API.Services;

public class SchoolClassService : ISchoolClassService
{
    private readonly ApplicationDbContext _context;

    public SchoolClassService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClassResponse> CreateClassAsync(CreateClassRequest request)
    {
        var schoolClass = new SchoolClass
        {
            Name = request.Name.Trim(),
            TotalSeats = request.TotalSeats
        };

        _context.SchoolClasses.Add(schoolClass);
        await _context.SaveChangesAsync();

        return await MapToResponseAsync(schoolClass);
    }

    public async Task<List<ClassResponse>> GetAllClassesAsync()
    {
        var classes = await _context.SchoolClasses
            .OrderBy(c => c.Name)
            .ToListAsync();

        var responses = new List<ClassResponse>();

        foreach (var schoolClass in classes)
        {
            responses.Add(await MapToResponseAsync(schoolClass));
        }

        return responses;
    }

    public async Task<ClassResponse?> GetClassByIdAsync(Guid classId)
    {
        var schoolClass = await _context.SchoolClasses
            .FirstOrDefaultAsync(c => c.Id == classId);

        if (schoolClass == null)
            return null;

        return await MapToResponseAsync(schoolClass);
    }

    private async Task<ClassResponse> MapToResponseAsync(SchoolClass schoolClass)
    {
        var now = DateTime.UtcNow;

        var heldSeats = await _context.AdmissionHolds.CountAsync(h =>
            h.ClassId == schoolClass.Id &&
            h.Status == HoldStatus.HELD &&
            h.ExpiresAt > now);

        var confirmedSeats = await _context.AdmissionHolds.CountAsync(h =>
            h.ClassId == schoolClass.Id &&
            h.Status == HoldStatus.CONFIRMED);

        return new ClassResponse
        {
            Id = schoolClass.Id,
            Name = schoolClass.Name,
            TotalSeats = schoolClass.TotalSeats,
            HeldSeats = heldSeats,
            ConfirmedSeats = confirmedSeats,
            AvailableSeats = schoolClass.TotalSeats - heldSeats - confirmedSeats
        };
    }
}
