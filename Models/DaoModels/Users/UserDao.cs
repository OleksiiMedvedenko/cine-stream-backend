using System.ComponentModel.DataAnnotations;

namespace Models.DaoModels.Users
{
    public class UserDao
    {
        [Key]
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
