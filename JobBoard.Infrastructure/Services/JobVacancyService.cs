using JobBoard.Application.DTOs.JobVacancy;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace JobBoard.Infrastructure.Services;

public class JobVacancyService : IJobVacancyService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    public JobVacancyService(ApplicationDbContext context,  IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<JobVacancyResponse?> CreateAsync(Guid userId, CreateJobVacancyRequest? request)
    {
        if(userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if(request == null)
            throw new ArgumentNullException(nameof(request));
        var userFromDb = _context.Users.FirstOrDefault(u => u.Id == userId);
        if (userFromDb == null)
            throw new UnauthorizedAccessException("User not found");
        JobVacancy jobVacancy = new JobVacancy()
        {
            Title = request.Title,
            Description = request.Description,
            Location = request.Location ?? string.Empty,
            Salary = request.Salary,
            Type = request.Type,
            IsActive = request.IsActive ?? true,
            ExpiresAt = request.ExpiresAt,
            userId = userFromDb.Id
        };
        _context.JobVacancies.Add(jobVacancy);
        await _context.SaveChangesAsync();
        return new JobVacancyResponse()
        {
            Title = jobVacancy.Title,
            Description = jobVacancy.Description,
            Location = jobVacancy.Location,
            Salary = jobVacancy.Salary,
            Type = jobVacancy.Type,
            IsActive = jobVacancy.IsActive,
            ExpiresAt = jobVacancy.ExpiresAt
        };
    }

    public async Task<JobVacancyResponse> GetByIdAsync(Guid jobVacancyId)
    {
      if(jobVacancyId == Guid.Empty)
          throw new ArgumentNullException(nameof(jobVacancyId));
      var jobVacancyFromDb = await _context.JobVacancies.FirstOrDefaultAsync(j => j.Id == jobVacancyId);
      if(jobVacancyFromDb == null)
          throw new ArgumentNullException("Job Vacancy not found");
      var jobVacancyResponse = _mapper.Map<JobVacancyResponse>(jobVacancyFromDb);
      return jobVacancyResponse;
    }

    public async Task<IEnumerable<JobVacancyResponse>> GetAllAsync()
    {
        var jobVacancies = await _context.JobVacancies.
            AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<JobVacancyResponse>>(jobVacancies);
    }

    public async Task<JobVacancyResponse> UpdateAsync(Guid id, UpdateJobVacancyRequest request)
    {
       if(request == null)
           throw new ArgumentNullException(nameof(request));
       if(id == Guid.Empty)
           throw new ArgumentNullException(nameof(id));
       var jobVacancyFromDb = await _context.JobVacancies.FirstOrDefaultAsync(j => j.Id == id);
       if(jobVacancyFromDb == null)
           throw new ArgumentNullException("Job Vacancy not found");
       jobVacancyFromDb.Title = request.Title;
       jobVacancyFromDb.Description = request.Description;
       jobVacancyFromDb.Location = request.Location;
       jobVacancyFromDb.Salary = request.Salary;
       jobVacancyFromDb.Type = request.Type;
       jobVacancyFromDb.IsActive = request.IsActive ?? true;
       jobVacancyFromDb.ExpiresAt = request.ExpiresAt;
       jobVacancyFromDb.UpdatedAt = DateTime.UtcNow;
       _context.Update(jobVacancyFromDb);
       await _context.SaveChangesAsync();
       return _mapper.Map<JobVacancyResponse>(jobVacancyFromDb);
    }

    public async Task<bool> SoftDeleteAsync(Guid jobVacancyId)
    {
        if (jobVacancyId == Guid.Empty)
            throw new ArgumentNullException(nameof(jobVacancyId));
        var jobVacancyFromDb = await _context.JobVacancies.FirstOrDefaultAsync(j => j.Id == jobVacancyId);
        if (jobVacancyFromDb == null)
            throw new ArgumentNullException(nameof(jobVacancyFromDb));
        jobVacancyFromDb.DeletedAt = DateTime.UtcNow;
        _context.JobVacancies.Update(jobVacancyFromDb);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid jobVacancyId)
    {
        if (jobVacancyId == Guid.Empty)
            throw new ArgumentNullException(nameof(jobVacancyId));
        var jobVacanyFromDb =
            await _context.JobVacancies.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == jobVacancyId)
            ?? throw new ArgumentNullException("Job Vacancy not found");
        _context.JobVacancies.Remove(jobVacanyFromDb);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RestoreAsync(Guid jobVacancyId)
    {
        if (jobVacancyId == Guid.Empty)
            throw new ArgumentNullException(nameof(jobVacancyId));
        var jobVacanyFromDb =
            await _context.JobVacancies.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == jobVacancyId)
            ?? throw new ArgumentNullException("Job Vacancy not found");
        if (jobVacanyFromDb.DeletedAt == null)
            return false;
        jobVacanyFromDb.DeletedAt = null;
        _context.Update(jobVacanyFromDb);
        await _context.SaveChangesAsync();
        return true;
    }
}