using Microsoft.AspNetCore.Mvc;
using SchoolAdmission.API.DTOs.Holds;
using SchoolAdmission.API.Services.Interfaces;

namespace SchoolAdmission.API.Controllers;

[ApiController]
[Route("")]
public class AdmissionHoldsController : ControllerBase
{
    private readonly IAdmissionHoldService _admissionHoldService;

    public AdmissionHoldsController(IAdmissionHoldService admissionHoldService)
    {
        _admissionHoldService = admissionHoldService;
    }

    [HttpPost("classes/{classId:guid}/holds")]
    public async Task<ActionResult<CreateHoldResponse>> CreateHold(
        Guid classId,
        [FromHeader(Name = "X-Student-Id")] string studentId)
    {
        var hold = await _admissionHoldService.CreateHoldAsync(classId, studentId);
        return StatusCode(StatusCodes.Status201Created, hold);
    }

    [HttpGet("holds/{holdId:guid}")]
    public async Task<ActionResult<HoldResponse>> GetHold(Guid holdId)
    {
        var hold = await _admissionHoldService.GetHoldByIdAsync(holdId);

        if (hold == null)
            return NotFound(new { message = "Admission hold not found." });

        return Ok(hold);
    }

    [HttpPost("holds/{holdId:guid}/confirm")]
    public async Task<ActionResult<HoldResponse>> ConfirmHold(
        Guid holdId,
        [FromHeader(Name = "X-Student-Id")] string studentId)
    {
        var hold = await _admissionHoldService.ConfirmHoldAsync(holdId, studentId);

        if (hold == null)
            return NotFound(new { message = "Admission hold not found." });

        return Ok(hold);
    }

    [HttpDelete("holds/{holdId:guid}")]
    public async Task<IActionResult> CancelHold(
        Guid holdId,
        [FromHeader(Name = "X-Student-Id")] string studentId)
    {
        var cancelled = await _admissionHoldService.CancelHoldAsync(holdId, studentId);

        if (!cancelled)
            return NotFound(new { message = "Admission hold not found." });

        return NoContent();
    }

    [HttpGet("me/holds")]
    public async Task<ActionResult<List<HoldResponse>>> GetMyHolds(
        [FromHeader(Name = "X-Student-Id")] string studentId)
    {
        var holds = await _admissionHoldService.GetStudentHoldsAsync(studentId);
        return Ok(holds);
    }
}
