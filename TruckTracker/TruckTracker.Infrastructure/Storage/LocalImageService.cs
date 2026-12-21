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

        if (string.IsNullOrWhiteSpace(folder) ||
            folder != Path.GetFileName(folder))
        {
            throw new InvalidFileException("Invalid image folder.");
        }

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

        await using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);

        if (memoryStream.Length > MaxFileSize)
            throw new InvalidFileException("Image size cannot exceed 2 MB.");

        if (memoryStream.Length == 0)
            throw new InvalidFileException("The image file is empty.");

        var bytes = memoryStream.ToArray();

        if (!ContentMatchesExtension(bytes, extension))
            throw new InvalidFileException("The file content is not a valid image.");

        await File.WriteAllBytesAsync(filePath, bytes);

        return $"/images/{folder}/{uniqueFileName}";
    }

    private static bool ContentMatchesExtension(byte[] bytes, string extension) => extension switch
    {
        ".jpg" or ".jpeg" => bytes.Length >= 3 &&
            bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF,
        ".png" => bytes.Length >= 8 &&
            bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
        ".webp" => bytes.Length >= 12 &&
            bytes.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8),
        _ => false
    };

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