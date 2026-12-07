using System.ComponentModel.DataAnnotations.Schema;

namespace JobBoard.Domain.Entities;

public class UserRole
{
    public Guid Id { get; set; }
    // @TODO: what's meaning of virtual
    public Guid UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; }
    public Guid RoleId { get; set; }
    [ForeignKey(nameof(RoleId))]
    public virtual Role Role { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
