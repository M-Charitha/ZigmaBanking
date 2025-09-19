using System.ComponentModel.DataAnnotations;
namespace ZigmaBanking.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime LastLogin { get; set; }= DateTime.UtcNow;
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null;
    }
}
