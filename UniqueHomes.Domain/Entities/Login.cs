using System;
using System.Collections.Generic;
using System.Text;

namespace UniqueHomes.Domain.Entities
{
    public class Login
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public int RoleId { get; set; } 
    }
}
