using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Auth;

namespace TruckTracker.Core.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }

}
