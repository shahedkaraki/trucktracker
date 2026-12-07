namespace TruckTracker.Core.DTOs.Auth;



public record LoginRequestDto
    (
    string Email,
    string Password
    );


public record LoginResponseDto(
    string Token,
    DateTime ExpiresAt,
    int UserId,
    string FullName,
    string Role,
    bool MustChangePassword);