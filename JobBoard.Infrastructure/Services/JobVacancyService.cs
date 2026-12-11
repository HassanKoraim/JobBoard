using JobBoard.Application.DTOs.JobVacancy;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Infrastructure.Persistence;

namespace JobBoard.Infrastructure.Services;

public class JobVacancyService : IJobVacancyService
{
    private readonly ApplicationDbContext _context;
    public JobVacancyService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<JobVacancyResponse?> CreateAsync(Guid userId, CreateJobVacancyRequest? request)
    {
        if(userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        if(request == null)
            throw new ArgumentNullException(nameof(request));
        if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.Description))
            throw new ArgumentException("Title and Description cannot be null or empty");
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
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<JobVacancyResponse>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<JobVacancyResponse> UpdateAsync(Guid id, Guid userId, UpdateJobVacancyRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteAsync(Guid jobVacancyId, Guid userId)
    {
        throw new NotImplementedException();
    }
}