using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Users;

namespace TruckTracker.Core.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task<UserResponseDto> GetByIdAsync(int id);

    Task<UserResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);

    Task<string> UpdateProfilePhotoAsync(
        int userId,
        Stream fileStream,
        string fileName,
        long length
    );

    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);

    Task<PagedResult<UserResponseDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        string? role
    );

    Task ChangeRoleAsync(int adminId, int userId, ChangeRoleDto dto);

    Task SetActiveAsync(int adminId, int userId, bool isActive);
}