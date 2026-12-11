using JobBoard.Domain.Entities.Enums;

namespace JobBoard.Application.DTOs.JobVacancy;

public class CreateJobVacancyRequest
{
    public string Title  { get; set; }
    public string Description { get; set; }
    public string? Location { get; set; }
    public float? Salary { get; set; }
    public JobVacanciesType Type { get; set; }
    public bool? IsActive { get; set; } 
    public DateTime? ExpiresAt { get; set; }
}