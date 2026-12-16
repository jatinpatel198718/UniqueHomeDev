using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Application.DTO;
using UniqueHomes.Domain.Entities;


namespace UniqueHomes.Application.Service
{
    public interface IUsersService
    {
        Task<List<Users>> GetAllAsync();

        Task<Users?> GetByIdAsync(int id);

        Task<Users> AddAsync(Users user);

        Task UpdateAsync(Users user);

        Task DeleteAsync(int id);
    }
}
