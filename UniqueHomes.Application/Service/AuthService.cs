using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Application.DTO;
using UniqueHomes.Domain.Entities;
using UniqueHomes.Domain.Interfaces;


namespace UniqueHomes.Application.Service
{

    public class AuthService : IAuthService
    {
        private readonly ILoginRepository _iLoginRepository;        

        public AuthService(
            ILoginRepository LoginRepository)
        {
            _iLoginRepository = LoginRepository;
        }

        public async Task<LoginResponseDTO?> LoginAsync(
            LoginRequestDTO request)
        {
            var user =
                await _iLoginRepository.GetByUsernameAsync(
                    request.Username);

            if (user == null)
                return null;
            var passwordHasher = new PasswordHasher<object>();
           
            var isValid =
                passwordHasher.VerifyHashedPassword(null,
    user.Password,
    request.Password);
            if (isValid == PasswordVerificationResult.Failed)
            {
                return null;
            }


            var token = _iLoginRepository.GenerateToken(user);

            return new LoginResponseDTO
            {
                Token = token
            };
        }
    }
}

