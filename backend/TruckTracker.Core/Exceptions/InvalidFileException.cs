
namespace TruckTracker.Core.Exceptions;

public class InvalidFileException : BadRequestException
{
    public InvalidFileException(string message) : base(message)
    {
    }
}
