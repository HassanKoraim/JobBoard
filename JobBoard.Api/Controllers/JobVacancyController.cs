using System.IdentityModel.Tokens.Jwt;
using JobBoard.Application.DTOs.JobVacancy;
using System.Security.Claims;
using JobBoard.Api.Extensions;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Domain.Entities.Enums;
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
    [Authorize(Policy = nameof(Permissions.CreateJobVacancy))]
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

    [Authorize]
    [HttpGet("getById/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var response = await _jobVacancyService.GetByIdAsync(id);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
     
    }

    [Authorize]
    [HttpGet("getAll")] 
    public async Task<IActionResult> GetAll()
    {
        var jobVacanciesResponse = await _jobVacancyService.GetAllAsync();
        return Ok(jobVacanciesResponse);
    }

    [Authorize(Policy = nameof(Permissions.UpdateJobVacancy))]
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobVacancyRequest? request)
    {
        try
        {
            var response = await _jobVacancyService.UpdateAsync(id,  request);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
     
    }

    [Authorize(Policy = nameof(Permissions.DeleteJobVacancy))]
    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var response = await _jobVacancyService.SoftDeleteAsync(id);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Policy = nameof(Permissions.RestoreJobVacancy))]
    [HttpPost("restore/{id}")]
    public async Task<IActionResult> Restore(Guid id)
    {
        try
        {
            var response = await _jobVacancyService.RestoreAsync(id);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize(Policy = nameof(Permissions.HardDeleteJobVacancy))]
    [HttpPost("hardDelete/{id}")]
    public async Task<IActionResult> HardDelete(Guid id)
    {
        try
        {
            var response = await _jobVacancyService.HardDeleteAsync(id);
            return Ok(response);
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
}