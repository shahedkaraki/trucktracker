
namespace TruckTracker.Core.Storage;

public interface IImageService
{
    Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        string contentType
    );

    Task DeleteAsync(string? imageUrl);
}
