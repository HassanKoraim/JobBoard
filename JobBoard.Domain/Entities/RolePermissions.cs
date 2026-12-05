namespace JobBoard.Domain.Entities;

public class RolePermissions
{
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public virtual Role? Role { get; set; }
    public Guid PermissionId { get; set; }
    public virtual Permission? Permission { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}