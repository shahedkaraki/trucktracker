using TruckTracker.Core.DTOs.Users;

namespace TruckTracker.Core.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task<UserResponseDto> GetByIdAsync(int id);
    Task<UserResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    Task UpdateProfilePhotoAsync(
    int userId,
    Stream fileStream,
    string fileName,
    string contentType
);

    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
}