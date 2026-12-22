using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Exceptions
{
    public class ForbiddenException(string message) : Exception(message);
}
