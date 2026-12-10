using JobBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace JobBoard.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration :  IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
       builder.ToTable("RefreshTokens");
       builder.HasKey(p => p.Id);
       builder.Property(p => p.CreatedAt).IsRequired();
    }
}