using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SchoolAdmission.API.Data;
using SchoolAdmission.API.DTOs.Holds;
using SchoolAdmission.API.Exceptions;
using SchoolAdmission.API.Models;
using SchoolAdmission.API.Services.Interfaces;

namespace SchoolAdmission.API.Services;

public class AdmissionHoldService : IAdmissionHoldService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AdmissionHoldService(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<CreateHoldResponse> CreateHoldAsync(Guid classId, string studentId)
    {
        studentId = studentId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(studentId) || studentId.Length > 100)
            throw new AdmissionException("Invalid student ID.", 400);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var schoolClass = await _context.SchoolClasses
                .FromSqlInterpolated(
                    $"SELECT * FROM \"SchoolClasses\" WHERE \"Id\" = {classId} FOR UPDATE")
                .FirstOrDefaultAsync();

            if (schoolClass == null)
                throw new AdmissionException("School class not found.", 404);

            var now = DateTime.UtcNow;

            var existingApplication = await _context.AdmissionHolds
                .AnyAsync(h =>
                    h.ClassId == classId &&
                    h.StudentId == studentId &&
                    (h.Status == HoldStatus.CONFIRMED ||
                     (h.Status == HoldStatus.HELD && h.ExpiresAt > now)));

            if (existingApplication)
                throw new AdmissionException(
                    "You already have an active or confirmed application for this class.",
                    409);

            var occupiedSeats = await _context.AdmissionHolds
                .CountAsync(h =>
                    h.ClassId == classId &&
                    (h.Status == HoldStatus.CONFIRMED ||
                     (h.Status == HoldStatus.HELD && h.ExpiresAt > now)));

            if (occupiedSeats >= schoolClass.TotalSeats)
                throw new AdmissionException("No seats are available.", 409);

            var holdDuration = _configuration.GetValue<int?>("HOLD_DURATION_SECONDS") ?? 600;

            if (holdDuration <= 0)
                holdDuration = 600;

            var hold = new AdmissionHold
            {
                ClassId = classId,
                StudentId = studentId,
                Status = HoldStatus.HELD,
                CreatedAt = now,
                ExpiresAt = now.AddSeconds(holdDuration)
            };

            _context.AdmissionHolds.Add(hold);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new CreateHoldResponse
            {
                HoldId = hold.Id,
                ClassId = hold.ClassId,
                StudentId = hold.StudentId,
                Status = hold.Status.ToString(),
                ExpiresAt = hold.ExpiresAt
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<HoldResponse?> GetHoldByIdAsync(Guid holdId)
    {
        var now = DateTime.UtcNow;

        await _context.AdmissionHolds
            .Where(h => h.Id == holdId &&
                        h.Status == HoldStatus.HELD &&
                        h.ExpiresAt <= now)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(h => h.Status, HoldStatus.EXPIRED));

        var hold = await _context.AdmissionHolds
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == holdId);

        return hold == null ? null : MapToResponse(hold);
    }

    public async Task<HoldResponse?> ConfirmHoldAsync(Guid holdId, string studentId)
    {
        studentId = studentId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(studentId) || studentId.Length > 100)
            throw new AdmissionException("Invalid student ID.", 400);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var classId = await _context.AdmissionHolds
            .Where(h => h.Id == holdId)
            .Select(h => (Guid?)h.ClassId)
            .FirstOrDefaultAsync();

        if (classId == null)
            return null;

        var schoolClass = await _context.SchoolClasses
            .FromSqlInterpolated(
                $"SELECT * FROM \"SchoolClasses\" WHERE \"Id\" = {classId.Value} FOR UPDATE")
            .FirstOrDefaultAsync();

        if (schoolClass == null)
            return null;

        var hold = await _context.AdmissionHolds
            .FromSqlInterpolated(
                $"SELECT * FROM \"AdmissionHolds\" WHERE \"Id\" = {holdId} FOR UPDATE")
            .FirstOrDefaultAsync();

        if (hold == null || hold.StudentId != studentId)
            return null;

        if (hold.Status == HoldStatus.CONFIRMED)
        {
            await transaction.CommitAsync();
            return MapToResponse(hold);
        }

        if (hold.Status != HoldStatus.HELD)
            throw new AdmissionException("This hold cannot be confirmed.", 409);

        if (hold.ExpiresAt <= DateTime.UtcNow)
        {
            hold.Status = HoldStatus.EXPIRED;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            throw new AdmissionException("This hold has expired.", 409);
        }

        hold.Status = HoldStatus.CONFIRMED;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapToResponse(hold);
    }

    public async Task<bool> CancelHoldAsync(Guid holdId, string studentId)
    {
        studentId = studentId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(studentId) || studentId.Length > 100)
            throw new AdmissionException("Invalid student ID.", 400);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var hold = await _context.AdmissionHolds
            .FromSqlInterpolated(
                $"SELECT * FROM \"AdmissionHolds\" WHERE \"Id\" = {holdId} FOR UPDATE")
            .FirstOrDefaultAsync();

        if (hold == null || hold.StudentId != studentId)
            return false;

        if (hold.Status == HoldStatus.CANCELLED)
            return true;

        if (hold.Status != HoldStatus.HELD)
            throw new AdmissionException("Only active holds can be cancelled.", 409);

        if (hold.ExpiresAt <= DateTime.UtcNow)
        {
            hold.Status = HoldStatus.EXPIRED;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            throw new AdmissionException("This hold has expired.", 409);
        }

        hold.Status = HoldStatus.CANCELLED;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

public async Task<List<HoldResponse>> GetStudentHoldsAsync(string studentId)
    {
        studentId = studentId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(studentId) || studentId.Length > 100)
            throw new AdmissionException("Invalid student ID.", 400);

        var now = DateTime.UtcNow;

        await _context.AdmissionHolds
            .Where(h => h.StudentId == studentId &&
                        h.Status == HoldStatus.HELD &&
                        h.ExpiresAt <= now)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(h => h.Status, HoldStatus.EXPIRED));

        var holds = await _context.AdmissionHolds
            .Where(h => h.StudentId == studentId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();

        return holds.Select(MapToResponse).ToList();
    }
    private static HoldResponse MapToResponse(AdmissionHold hold)
{
    return new HoldResponse
    {
        HoldId = hold.Id,
        ClassId = hold.ClassId,
        StudentId = hold.StudentId,
        Status = hold.Status.ToString(),
        CreatedAt = hold.CreatedAt,
        ExpiresAt = hold.ExpiresAt
    };
}
}



