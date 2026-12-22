namespace TruckTracker.Core.Storage;

public interface IImageService
{
    Task<string> SaveImageAsync(
        Stream stream,
        string fileName,
        long length,
        string folder
    );

    Task DeleteImage(string? imageUrl);
}