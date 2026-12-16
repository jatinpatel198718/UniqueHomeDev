using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Domain.Entities;

namespace UniqueHomes.Domain.Interfaces
{
    public interface IUsersRepository
    {
        Task<List<Users>> GetAllAsync();

        Task<Users?> GetByIdAsync(int id);

        Task<Users> AddAsync(Users user);

        Task UpdateAsync(Users user);

        Task DeleteAsync(int id);
    }
}
