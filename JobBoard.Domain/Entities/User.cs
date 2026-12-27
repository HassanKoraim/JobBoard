namespace JobBoard.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public List<RefreshToken>? RefreshTokens { get; set; }
    public List<JobVacancy>? JobVacancies { get; set; }
    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; } = null;
    public DateTime? DeletedAt { get; set; } = null;
}