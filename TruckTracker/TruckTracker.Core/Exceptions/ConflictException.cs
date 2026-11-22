using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Exceptions
{
    public class ConflictException(string message) : Exception(message);
}
