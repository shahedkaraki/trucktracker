using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Exceptions
{
    public class NotFoundException(string message) : Exception(message);
}
