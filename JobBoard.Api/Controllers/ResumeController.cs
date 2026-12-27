using JobBoard.Api.Extensions;
using JobBoard.Application.DTOs.Resume;
using JobBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResumeController : Controller
{
    private readonly IResumeService _resumeService;

    public ResumeController(IResumeService resumeService)
    {
        _resumeService = resumeService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ResumeResponse>> Upload(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Please select a PDF or DOCX file to upload." });
        try
        {
            var userId = User.GetUserId();
            await using var stream = file.OpenReadStream();
            var result = await _resumeService.UploadAndExtractAsync(
                userId,
                stream,
                file.FileName,
                file.Length
               );

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
    // @TODO: add make action method 'getmyResume'
    
    [AllowAnonymous] 
    [HttpPost("parse-text")]
    public async Task<ActionResult<ParsedResumeData>> ParseText(
        [FromBody] ParseResumeTextRequest request,
        [FromServices] IAiResumeParserService aiResumeParserServiceService)
    {
        if (string.IsNullOrWhiteSpace(request.RawText))
            return BadRequest(new { message = "RawText is required." });

        var result = await aiResumeParserServiceService.ParseAsync(request.RawText);
        return Ok(result);
    }
}