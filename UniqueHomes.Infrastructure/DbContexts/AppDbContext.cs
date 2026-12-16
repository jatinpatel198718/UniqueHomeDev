
using System;
using System.Collections.Generic;
using System.Text;

using System.Reflection.Metadata;
using UniqueHomes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace UniqueHomes.Infrastructure.DbContexts
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<Users> Users => Set<Users>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .HasKey(x => x.UserId);
        }
    }
}
