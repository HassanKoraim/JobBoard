using JobBoard.Domain.Entities;
using JobBoard.Domain.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JobBoard.Infrastructure.Persistence;

public class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        // 1. Seed Roles if the table is empty
        if (!await context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new() { Name = Roles.Admin, Description = "Full system access" },
                new() { Name = Roles.CompanyOwner, Description = "Can post and manage jobs" },
                new() { Name = Roles.User, Description = "Can browse and apply to jobs" }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // 2. Single source of truth for all permissions (add future permissions here)
        var allPermissions = new List<Permission>
        {
            new() { Name = Permissions.jobs_create, Description = "Create job postings" },
            new() { Name = Permissions.jobs_update, Description = "Edit job postings" },
            new() { Name = Permissions.job_delete, Description = "Delete job postings" },
            new() { Name = Permissions.applications_submit, Description = "Apply to job postings" },
            new() { Name = Permissions.applications_review, Description = "Review candidate applications" },
            new() { Name = Permissions.applications_done, Description = "for testing" },
            new() { Name = Permissions.test, Description = "for testing 2" },
        };

        // Insert only permissions that do not exist in the database yet
        var existingPermissionNames = await context.Permissions
            .Select(p => p.Name)
            .ToListAsync();

        var newPermissions = allPermissions
            .Where(p => !existingPermissionNames.Contains(p.Name))
            .ToList();

        if (newPermissions.Any())
        {
            await context.Permissions.AddRangeAsync(newPermissions);
            await context.SaveChangesAsync();
        }

        // 3. Automatically assign any unassigned permissions to the Admin role
        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == Roles.Admin);
        if (adminRole is not null)
        {
            var allDbPermissions = await context.Permissions.ToListAsync();
            var adminPermissionIds = await context.RolePermissions
                .Where(rp => rp.RoleId == adminRole.Id)
                .Select(rp => rp.PermissionId)
                .ToListAsync();

            var missingAdminPermissions = allDbPermissions
                .Where(p => !adminPermissionIds.Contains(p.Id))
                .Select(p => new RolePermissions
                {
                    RoleId = adminRole.Id,
                    PermissionId = p.Id
                })
                .ToList();

            if (missingAdminPermissions.Any())
            {
                await context.RolePermissions.AddRangeAsync(missingAdminPermissions);
                await context.SaveChangesAsync();
            }
        }

        // 4. Assign default permissions to CompanyOwner and User on initial setup
        /*var companyOwnerRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == Roles.CompanyOwner);
        if (companyOwnerRole is not null && !await context.RolePermissions.AnyAsync(rp => rp.RoleId == companyOwnerRole.Id))
        {
            var ownerAllowed = new[]
            {
                Permissions.jobs_create,
                Permissions.jobs_update,
                Permissions.job_delete,
                Permissions.applications_review
            };

            var ownerPermissions = await context.Permissions
                .Where(p => ownerAllowed.Contains(p.Name))
                .Select(p => new RolePermissions
                {
                    RoleId = companyOwnerRole.Id,
                    PermissionId = p.Id
                })
                .ToListAsync();

            await context.RolePermissions.AddRangeAsync(ownerPermissions);
            await context.SaveChangesAsync();
        }

        var userRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == Roles.User);
        if (userRole is not null && !await context.RolePermissions.AnyAsync(rp => rp.RoleId == userRole.Id))
        {
            var applyPermission = await context.Permissions
                .FirstOrDefaultAsync(p => p.Name == Permissions.applications_submit);

            if (applyPermission is not null)
            {
                await context.RolePermissions.AddAsync(new RolePermissions
                {
                    RoleId = userRole.Id,
                    PermissionId = applyPermission.Id
                });
                await context.SaveChangesAsync();
            }
        }*/
    }
}