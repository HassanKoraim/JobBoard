using JobBoard.Domain.Entities.Enums;

namespace JobBoard.Domain.Entities;

public class Role
{
    public Guid Id { get; set; }
    public Roles Name { get; set; }
    public string? Description { get; set; } = null;
    
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermissions> RolePermissions { get; set; } = new List<RolePermissions>();
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}