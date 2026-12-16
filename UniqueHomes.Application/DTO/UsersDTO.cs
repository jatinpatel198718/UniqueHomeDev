using System;
using System.Collections.Generic;
using System.Text;

namespace UniqueHomes.Application.DTO
{
    public class UsersDTO
    {
        public int UserId { get; set; }
        public int UserName { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
