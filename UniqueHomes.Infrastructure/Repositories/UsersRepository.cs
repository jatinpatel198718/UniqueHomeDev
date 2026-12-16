
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UniqueHomes.Domain.Entities;
using UniqueHomes.Domain.Interfaces;
using UniqueHomes.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Identity;

namespace UniqueHomes.Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly AppDbContext _context;

        public UsersRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Users>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<Users?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<Users> AddAsync(Users user)
        {

            var passwordHasher = new PasswordHasher<object>();

            string password = user.Password;

            string hashedPassword =
                passwordHasher.HashPassword(null, password);
            user.Password = hashedPassword;
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return user;
        }

        public async Task UpdateAsync(Users user)
        {
            var passwordHasher = new PasswordHasher<object>();

            string password = user.Password;

            string hashedPassword =
                passwordHasher.HashPassword(null, password);
            user.Password = hashedPassword;
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user =
                await _context.Users.FindAsync(id);

            if (user != null)
            {
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();
            }
        }
    }
}
