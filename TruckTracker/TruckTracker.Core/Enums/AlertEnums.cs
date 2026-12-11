using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Enums;

public enum AlertType
{
    Speeding,
    RestrictedZone
}

public enum AlertStatus
{
    Open,
    Acknowledged,
    Resolved
}
