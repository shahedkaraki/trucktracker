using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Constants;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data;

public static class DbSeeder
{
    public const string AdminEmail = "admin@trucktrack.local";
    public const string AdminPassword = "Admin@123";

    public static void Seed(AppDbContext context)
    {
        // Seed roles if they do not exist
        foreach (var roleName in Roles.All)
        {
            if (!context.Roles.Any(r => r.Name == roleName))
            {
                context.Roles.Add(new Role
                {
                    Name = roleName
                });
            }
        }

        context.SaveChanges();

        // Do not create the admin again if it already exists
        if (context.Users.Any(u => u.Email == AdminEmail))
            return;

        var adminRole = context.Roles.First(r => r.Name == Roles.Admin);

        var admin = new User
        {
            RoleId = adminRole.Id,
            FullName = "System Admin",
            Email = AdminEmail,
            PhoneNumber = "0790000000",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword),
            MustChangePassword = false
        };

        context.Users.Add(admin);
        context.SaveChanges();
    }

    public static async Task SeedAsync(AppDbContext context)
    {
        foreach (var roleName in Roles.All)
        {
            if (!await context.Roles.AnyAsync(r => r.Name == roleName))
            {
                context.Roles.Add(new Role
                {
                    Name = roleName
                });
            }
        }

        await context.SaveChangesAsync();

        if (await context.Users.AnyAsync(u => u.Email == AdminEmail))
            return;

        var adminRole = await context.Roles.FirstAsync(r => r.Name == Roles.Admin);

        var admin = new User
        {
            RoleId = adminRole.Id,
            FullName = "System Admin",
            Email = AdminEmail,
            PhoneNumber = "0790000000",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword),
            MustChangePassword = false
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}