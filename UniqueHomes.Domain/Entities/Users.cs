using System.ComponentModel.DataAnnotations;
namespace UniqueHomes.Domain.Entities;

public class Users
{
    [Key]
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public int RoleId { get; set; }
    public string Email { get; set; }
    public int CountryCode { get; set; }
    public string MobileNo { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int UpdatedBy { get; set; }
    public DateTime UpdatedOn { get; set; }
}
