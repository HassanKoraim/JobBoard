using JobBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobBoard.Infrastructure.Persistence.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermissions>
{
    public void Configure(EntityTypeBuilder<RolePermissions> builder)
    {
        builder.ToTable("rolePermissions");
        builder.HasKey(r => r.Id);
        builder.HasOne(r => r.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(r => r.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Permission)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(r => r.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt).IsRequired();
        builder.Property(p => p.DeletedAt).IsRequired();
        
    }
}