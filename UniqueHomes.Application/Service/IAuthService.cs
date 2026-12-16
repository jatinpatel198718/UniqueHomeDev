using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Application.DTO;

namespace UniqueHomes.Application.Service
{
    public interface IAuthService
    {
        Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO request);
    }
}
