using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Exceptions
{
    // 401: wrong email or password, or a deactivated account.
    public class UnauthorizedException(string message) : Exception(message);
}
