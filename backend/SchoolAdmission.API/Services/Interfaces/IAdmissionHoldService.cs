using SchoolAdmission.API.DTOs.Holds;

namespace SchoolAdmission.API.Services.Interfaces;

public interface IAdmissionHoldService
{
    Task<CreateHoldResponse> CreateHoldAsync(Guid classId, string studentId);

    Task<HoldResponse?> GetHoldByIdAsync(Guid holdId);

    Task<HoldResponse?> ConfirmHoldAsync(Guid holdId, string studentId);

    Task<bool> CancelHoldAsync(Guid holdId, string studentId);

    Task<List<HoldResponse>> GetStudentHoldsAsync(string studentId);
}
