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

public record RegisterRequestDto(
    string FullName,
    string Email,
    string PhoneNumber,
    string Password,
    string ConfirmPassword);

public record ForgotPasswordRequestDto(string Email);

public record ResetPasswordRequestDto(
    string Token,
    string Password,
    string ConfirmPassword);