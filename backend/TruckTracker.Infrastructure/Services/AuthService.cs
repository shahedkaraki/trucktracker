using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Auth;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;
using TruckTracker.Core.Settings;

namespace TruckTracker.Infrastructure.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens,
    IEmailSender emailSender,
    IOptions<FrontendSettings> frontendSettings,
    IValidator<LoginRequestDto> loginValidator,
    IValidator<RegisterRequestDto> registerValidator,
    IValidator<ForgotPasswordRequestDto> forgotPasswordValidator,
    IValidator<ResetPasswordRequestDto> resetPasswordValidator,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        await loginValidator.ValidateAndThrowAsync(dto);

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

    public async Task RegisterAsync(RegisterRequestDto dto)
    {
        await registerValidator.ValidateAndThrowAsync(dto);

        var email = dto.Email.Trim().ToLowerInvariant();

        if (await users.EmailExistsAsync(email))
            throw new ConflictException("This email is already registered.");

        var role = await users.GetRoleByNameAsync(Roles.Driver)
            ?? throw new BadRequestException("Driver role was not found.");

        var user = new User
        {
            RoleId = role.Id,
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            PasswordHash = hasher.Hash(dto.Password),
            MustChangePassword = false
        };

        await users.CreateAsync(user);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequestDto dto)
    {
        await forgotPasswordValidator.ValidateAndThrowAsync(dto);

        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(email);

        if (user is null || !user.IsActive)
            return;

        var token = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        user.PasswordResetTokenHash = HashToken(token);
        user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

        await users.UpdateAsync(user);

        var resetUrl =
            $"{frontendSettings.Value.BaseUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(token)}";

        var htmlBody = $"""
            <h2>Password Reset Request</h2>
            <p>Hello {System.Net.WebUtility.HtmlEncode(user.FullName)},</p>
            <p>You requested to reset your RoadSight password.</p>
            <p>
                <a href="{resetUrl}">Reset Your Password</a>
            </p>
            <p>This link expires in 15 minutes and can only be used once.</p>
            <p>If you did not request this, you can ignore this email.</p>
            """;

        try
        {
            await emailSender.SendAsync(
                user.Email,
                user.FullName,
                "RoadSight - Password Reset",
                htmlBody);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Password reset email could not be sent.");
        }
    }

    public async Task ResetPasswordAsync(ResetPasswordRequestDto dto)
    {
        await resetPasswordValidator.ValidateAndThrowAsync(dto);

        var tokenHash = HashToken(dto.Token);

        var user = await users.GetByPasswordResetTokenHashAsync(tokenHash);

        if (user is null ||
            !user.IsActive ||
            user.PasswordResetTokenExpiresAt is null ||
            user.PasswordResetTokenExpiresAt <= DateTime.UtcNow)
        {
            throw new BadRequestException(
                "The password reset link is invalid or has expired.");
        }

        user.PasswordHash = hasher.Hash(dto.Password);
        user.MustChangePassword = false;
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAt = null;

        await users.UpdateAsync(user);
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
