using Microsoft.AspNetCore.Mvc;
using SchoolAdmission.API.DTOs.Classes;
using SchoolAdmission.API.Services.Interfaces;

namespace SchoolAdmission.API.Controllers;

[ApiController]
[Route("classes")]
public class ClassesController : ControllerBase
{
    private readonly ISchoolClassService _schoolClassService;

    public ClassesController(ISchoolClassService schoolClassService)
    {
        _schoolClassService = schoolClassService;
    }

    [HttpPost]
    public async Task<ActionResult<ClassResponse>> CreateClass(
        CreateClassRequest request)
    {
        var createdClass = await _schoolClassService.CreateClassAsync(request);

        return CreatedAtAction(
            nameof(GetClassById),
            new { classId = createdClass.Id },
            createdClass
        );
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassResponse>>> GetAllClasses()
    {
        var classes = await _schoolClassService.GetAllClassesAsync();

        return Ok(classes);
    }

    [HttpGet("{classId:guid}")]
    public async Task<ActionResult<ClassResponse>> GetClassById(Guid classId)
    {
        var schoolClass = await _schoolClassService.GetClassByIdAsync(classId);

        if (schoolClass == null)
        {
            return NotFound(new
            {
                message = "School class not found."
            });
        }

        return Ok(schoolClass);
    }
}