
using TruckTracker.Core.Storage;
using Microsoft.AspNetCore.Hosting;
using TruckTracker.Core.Exceptions;
namespace TruckTracker.Infrastructure.Storage;

public class LocalImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;

    public LocalImageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        string contentType)
    {
        // Only allow image files.
        if (!contentType.StartsWith("image/"))
            throw new InvalidFileException("Only image files are allowed.");

        // Create a unique file name to avoid overwriting files.
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
            throw new InvalidFileException("Unsupported image format.");

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "profiles"
        );

        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using var output = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(output);

        return $"/uploads/profiles/{uniqueFileName}";
    }

    public Task DeleteAsync(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return Task.CompletedTask;

        var fileName = Path.GetFileName(imageUrl);
        var filePath = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "profiles",
            fileName
        );

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }
}
