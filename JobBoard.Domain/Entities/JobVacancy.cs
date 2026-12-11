using System.ComponentModel.DataAnnotations.Schema;
using JobBoard.Domain.Entities.Enums;

namespace JobBoard.Domain.Entities;

public class JobVacancy
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public float? Salary {get; set;}
    public JobVacanciesType Type { get; set; } = JobVacanciesType.FullTime;
    public bool IsActive { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    public Guid userId { get; set; }
    [ForeignKey(nameof(userId))]
    public User User { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}