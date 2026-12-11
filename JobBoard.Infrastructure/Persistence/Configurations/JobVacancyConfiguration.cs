using JobBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobBoard.Infrastructure.Persistence.Configurations;

public class JobVacancyConfiguration : IEntityTypeConfiguration<JobVacancy>
{
    public void Configure(EntityTypeBuilder<JobVacancy> builder)
    {
        builder.ToTable("JobVacancies");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired();
        builder.Property(x => x.Description).IsRequired();
        builder.Property(x => x.Location);
        builder.Property(x => x.Salary);
        builder.Property(x => x.userId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt);
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.Property(x => x.DeletedAt);
        builder.HasOne(v => v.User)
            .WithMany(u => u.JobVacancies)
            .HasForeignKey(v => v.userId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}