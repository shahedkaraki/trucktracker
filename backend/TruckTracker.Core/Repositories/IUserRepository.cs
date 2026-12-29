using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByPasswordResetTokenHashAsync(string tokenHash);
    Task<User?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email);

    Task<Role?> GetRoleByNameAsync(string name);

    Task<User> CreateAsync(User user);

    Task UpdateAsync(User user);
    Task<PagedResult<UserResponseDto>> GetPagedAsync(
       int page,
       int pageSize,
       string? search,
       string? role);

    Task<List<DriverOptionDto>>GetActiveDriversAsync();
}