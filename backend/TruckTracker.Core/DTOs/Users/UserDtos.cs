namespace TruckTracker.Core.DTOs.Users;

public record CreateUserDto(
    string FullName,
    string Email,
    string PhoneNumber,
    string Role,
    string TemporaryPassword,
    string? LicenceNumber = null,
    DateOnly? LicenceExpiry = null
);

public record UserResponseDto(
    int Id,
    string FullName,
    string Email,
    string PhoneNumber,
    string Role,
    bool IsActive,
    bool MustChangePassword,
    string? PhotoUrl,
    string? LicenceNumber,
    DateOnly? LicenceExpiry
);

public record ChangePasswordDto(
    string CurrentPassword,
    string NewPassword
);
public record UpdateProfileDto(
    string FullName,
    string PhoneNumber,
    string? LicenceNumber = null,
    DateOnly? LicenceExpiry = null
);
public record ChangeRoleDto(string Role);