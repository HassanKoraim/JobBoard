using System.Runtime.InteropServices;
using JobBoard.Application.DTOs.JobVacancy;

namespace JobBoard.Application.Interfaces;

public interface IJobVacancyService
{
    Task<JobVacancyResponse?> CreateAsync(Guid userId, CreateJobVacancyRequest request);
    Task<JobVacancyResponse> GetByIdAsync(Guid jobVacancyId);
    Task<IEnumerable<JobVacancyResponse>> GetAllAsync();
    Task<JobVacancyResponse> UpdateAsync(Guid id, Guid userId, UpdateJobVacancyRequest request);
    Task<bool> DeleteAsync(Guid jobVacancyId,  Guid userId);
}