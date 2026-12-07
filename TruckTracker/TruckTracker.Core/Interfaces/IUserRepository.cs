using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
}