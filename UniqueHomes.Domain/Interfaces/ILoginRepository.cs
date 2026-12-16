using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Domain.Entities;

namespace UniqueHomes.Domain.Interfaces
{
    public interface ILoginRepository
    {
        Task<Users> GetByUsernameAsync(string username);
        string GenerateToken(Users user);
    }
   
}
