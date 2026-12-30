using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;
namespace TruckTracker.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email) =>
        context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(int id) =>
        context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByPasswordResetTokenHashAsync(string tokenHash) =>
    context.Users
        .FirstOrDefaultAsync(u => u.PasswordResetTokenHash == tokenHash);

    public Task<bool> EmailExistsAsync(string email) =>
        context.Users.AnyAsync(u => u.Email == email);

    public Task<Role?> GetRoleByNameAsync(string name) =>
        context.Roles.FirstOrDefaultAsync(r => r.Name == name);

    public async Task<User> CreateAsync(User user)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync();
    }
    public async Task<PagedResult<UserResponseDto>> GetPagedAsync(
    int page,
    int pageSize,
    string? search,
    string? role)
    {
        var query = context.Users
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchText = search.Trim().ToLower();

            query = query.Where(u =>
                u.FullName.ToLower().Contains(searchText) ||
                u.Email.ToLower().Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role.Name == role);
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .OrderBy(u => u.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserResponseDto(
                u.Id,
                u.FullName,
                u.Email,
                u.PhoneNumber,
                u.Role.Name,
                u.IsActive,
                u.MustChangePassword,
                u.PhotoUrl,
                u.LicenceNumber,
                u.LicenceExpiry
            ))
            .ToListAsync();

        return new PagedResult<UserResponseDto>(
            users,
            page,
            pageSize,
            totalCount
        );
    }
    public Task<List<DriverOptionDto>> GetActiveDriversAsync() =>
          context.Users
         .AsNoTracking()
         .Where(u => u.IsActive && u.Role.Name == Roles.Driver)
         .OrderBy(u => u.FullName)
         .Select(u => new DriverOptionDto(u.Id, u.FullName))
         .ToListAsync();

}