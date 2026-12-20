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

        return MapToResponse(schoolClass);
    }

    public async Task<List<ClassResponse>> GetAllClassesAsync()
    {
        var classes = await _context.SchoolClasses
            .OrderBy(c => c.Name)
            .ToListAsync();

        return classes.Select(MapToResponse).ToList();
    }

    public async Task<ClassResponse?> GetClassByIdAsync(Guid classId)
    {
        var schoolClass = await _context.SchoolClasses
            .FirstOrDefaultAsync(c => c.Id == classId);

        if (schoolClass == null)
        {
            return null;
        }

        return MapToResponse(schoolClass);
    }

    private static ClassResponse MapToResponse(SchoolClass schoolClass)
    {
        return new ClassResponse
        {
            Id = schoolClass.Id,
            Name = schoolClass.Name,
            TotalSeats = schoolClass.TotalSeats,
            HeldSeats = 0,
            ConfirmedSeats = 0,
            AvailableSeats = schoolClass.TotalSeats
        };
    }
}