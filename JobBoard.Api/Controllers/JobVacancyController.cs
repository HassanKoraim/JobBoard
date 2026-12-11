using System.IdentityModel.Tokens.Jwt;
using JobBoard.Application.DTOs.JobVacancy;
using System.Security.Claims;
using JobBoard.Api.Extensions;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobVacancyController : Controller
{
    private readonly IJobVacancyService _jobVacancyService;

    public JobVacancyController(IJobVacancyService jobVacancyService)
    {
        _jobVacancyService = jobVacancyService;
    }
    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateJobVacancyRequest? request)
    {
        if(request == null)
            throw new ArgumentNullException();
        var userId = User.GetUserId();
        try
        {
            var response = await _jobVacancyService.CreateAsync(userId, request);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
        catch(UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}