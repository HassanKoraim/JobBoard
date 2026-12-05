namespace JobBoard.Domain.Entities;

public class UserRole
{
    public Guid Id { get; set; }
    // @TODO: what's meaning of virtual
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    public Guid RoleId { get; set; }
    public virtual Role Role { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
