using TruckTracker.Core.Storage;
using TruckTracker.Core.Exceptions;

namespace TruckTracker.Infrastructure.Storage;

public class LocalImageService : IImageService
{
    private const long MaxFileSize = 2 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];

    public async Task<string> SaveImageAsync(
        Stream stream,
        string fileName,
        long length,
        string folder)
    {
        if (length <= 0)
            throw new InvalidFileException("The image file is empty.");

        if (length > MaxFileSize)
            throw new InvalidFileException("Image size cannot exceed 2 MB.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new InvalidFileException("Unsupported image format.");

        // Only allow a simple folder name, not a path.
        if (string.IsNullOrWhiteSpace(folder) ||
            folder != Path.GetFileName(folder))
        {
            throw new InvalidFileException("Invalid image folder.");
        }

        // Save images under the API project's wwwroot/images folder.
        var webRoot = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot"
        );

        var uploadsFolder = Path.Combine(
            webRoot,
            "images",
            folder
        );

        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        // Check the actual stream size too, not only the supplied length.
        await using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);

        if (memoryStream.Length > MaxFileSize)
            throw new InvalidFileException("Image size cannot exceed 2 MB.");

        if (memoryStream.Length == 0)
            throw new InvalidFileException("The image file is empty.");

        await File.WriteAllBytesAsync(filePath, memoryStream.ToArray());

        return $"/images/{folder}/{uniqueFileName}";
    }

    public Task DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return Task.CompletedTask;

        var webRoot = Path.GetFullPath(
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")
        );

        var relativePath = imageUrl
            .Split('?')[0]
            .TrimStart('/', '\\')
            .Replace('/', Path.DirectorySeparatorChar);

        var filePath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath)
        );

        // Prevent deleting files outside wwwroot.
        var allowedRoot = webRoot + Path.DirectorySeparatorChar;

        if (!filePath.StartsWith(
                allowedRoot,
                StringComparison.OrdinalIgnoreCase))
        {
            return Task.CompletedTask;
        }

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }
}