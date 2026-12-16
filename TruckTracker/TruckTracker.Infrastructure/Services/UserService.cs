using FluentValidation;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Storage;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Infrastructure.Services;

public class UserService(
    IUserRepository users,
    IPasswordHasher hasher,
    IValidator<CreateUserDto> createValidator,
    IValidator<ChangePasswordDto> changeValidator,
    IImageService images
) : IUserService
{
    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);

        var email = dto.Email.Trim().ToLowerInvariant();

        if (await users.EmailExistsAsync(email))
            throw new ConflictException($"The email {email} is already used.");

        var role = await users.GetRoleByNameAsync(dto.Role)
            ?? throw new BadRequestException($"Unknown role {dto.Role}.");

        var isDriver = role.Name == Roles.Driver;

        var user = new User
        {
            RoleId = role.Id,
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            PasswordHash = hasher.Hash(dto.TemporaryPassword),
            MustChangePassword = true,
            LicenceNumber = isDriver ? dto.LicenceNumber : null,
            LicenceExpiry = isDriver ? dto.LicenceExpiry : null
        };

        await users.CreateAsync(user);

        return await GetByIdAsync(user.Id);
    }

    public async Task<UserResponseDto> GetByIdAsync(int id)
    {
        var user = await users.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} was not found.");

        return ToDto(user);
    }

    public async Task<UserResponseDto> UpdateProfileAsync(
        int userId,
        UpdateProfileDto dto)
    {
        var user = await users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        user.FullName = dto.FullName.Trim();
        user.PhoneNumber = dto.PhoneNumber.Trim();

        // Only drivers can update licence information.
        if (user.Role.Name == Roles.Driver)
        {
            user.LicenceNumber = dto.LicenceNumber;
            user.LicenceExpiry = dto.LicenceExpiry;
        }

        await users.UpdateAsync(user);

        return ToDto(user);
    }


    public async Task<string> UpdateProfilePhotoAsync(
     int userId,
     Stream fileStream,
     string fileName,
     long length)
    {
        var user = await users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        // Save the new photo.
        var newPhotoUrl = await images.SaveImageAsync(
            fileStream,
            fileName,
            length,
            "profiles"
        );

        var oldPhotoUrl = user.PhotoUrl;

        user.PhotoUrl = newPhotoUrl;

        await users.UpdateAsync(user);

        // Delete the old photo after successfully updating the user.
        await images.DeleteImage(oldPhotoUrl);

        return newPhotoUrl;
    }



    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        await changeValidator.ValidateAndThrowAsync(dto);

        var user = await users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        if (!hasher.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new BadRequestException("The current password is wrong.");

        user.PasswordHash = hasher.Hash(dto.NewPassword);
        user.MustChangePassword = false;

        await users.UpdateAsync(user);
    }

    private static UserResponseDto ToDto(User u) => new(
        u.Id,
        u.FullName,
        u.Email,
        u.PhoneNumber,
        u.Role.Name,
        u.IsActive,
        u.MustChangePassword,
        u.PhotoUrl,
        u.LicenceNumber,
        u.LicenceExpiry
    );
    public async Task<PagedResult<UserResponseDto>> GetPagedAsync(
    int page,
    int pageSize,
    string? search,
    string? role)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        return await users.GetPagedAsync(page, pageSize, search, role);
    }

    public async Task ChangeRoleAsync(
        int adminId,
        int userId,
        ChangeRoleDto dto)
    {
        if (adminId == userId)
            throw new BadRequestException("You cannot change your own role.");

        var user = await users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        var role = await users.GetRoleByNameAsync(dto.Role)
            ?? throw new BadRequestException($"Unknown role {dto.Role}.");

        user.RoleId = role.Id;

        await users.UpdateAsync(user);
    }

    public async Task SetActiveAsync(
        int adminId,
        int userId,
        bool isActive)
    {
        if (adminId == userId && !isActive)
            throw new BadRequestException("You cannot deactivate your own account.");

        var user = await users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        user.IsActive = isActive;

        await users.UpdateAsync(user);
    }
}