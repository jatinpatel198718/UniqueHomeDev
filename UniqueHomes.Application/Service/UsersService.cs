using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Domain.Entities;
using UniqueHomes.Domain.Interfaces;

namespace UniqueHomes.Application.Service
{
    public class UsersService: IUsersService
    {
        private readonly IUsersRepository _repository;

        public UsersService(IUsersRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Users>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<Users?> GetByIdAsync(int id)
            => _repository.GetByIdAsync(id);

        public Task<Users> AddAsync(Users user)
            => _repository.AddAsync(user);

        public Task UpdateAsync(Users user)
            => _repository.UpdateAsync(user);

        public Task DeleteAsync(int id)
            => _repository.DeleteAsync(id);

    }
}
