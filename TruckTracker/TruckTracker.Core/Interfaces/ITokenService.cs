using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(User user, string role);
    }
}
