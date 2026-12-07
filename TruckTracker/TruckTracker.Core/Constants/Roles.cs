
namespace TruckTracker.Core.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Dispatcher = "Dispatcher";
    public const string Driver = "Driver";

    public static readonly string[] All = [Admin, Dispatcher, Driver];
}
