using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    Task<Role?> GetRoleByNameAsync(string name);

    Task<User> CreateAsync(User user);

    Task UpdateAsync(User user);
}