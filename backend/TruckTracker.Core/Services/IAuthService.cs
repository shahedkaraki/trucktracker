using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Auth;

namespace TruckTracker.Core.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }

}
