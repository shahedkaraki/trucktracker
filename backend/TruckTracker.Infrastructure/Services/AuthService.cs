using FluentValidation;
using TruckTracker.Core.DTOs.Auth;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;

namespace TruckTracker.Infrastructure.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens,
    IValidator<LoginRequestDto> validator) : IAuthService
{
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        await validator.ValidateAndThrowAsync(dto);

        var user = await users.GetByEmailAsync(
            dto.Email.Trim().ToLowerInvariant());

        if (user is null || !hasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedException("This account is deactivated.");

        var (token, expiresAt) = tokens.CreateToken(user, user.Role.Name);

        return new LoginResponseDto(
            token,
            expiresAt,
            user.Id,
            user.FullName,
            user.Role.Name,
            user.MustChangePassword);
    }
}