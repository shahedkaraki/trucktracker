using TruckTracker.Core.DTOs.Users;

namespace TruckTracker.Core.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task<UserResponseDto> GetByIdAsync(int id);

    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
}