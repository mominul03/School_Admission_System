using SchoolAdmission.API.DTOs.Classes;

namespace SchoolAdmission.API.Services.Interfaces;

public interface ISchoolClassService
{
    Task<ClassResponse> CreateClassAsync(CreateClassRequest request);

    Task<List<ClassResponse>> GetAllClassesAsync();

    Task<ClassResponse?> GetClassByIdAsync(Guid classId);
}