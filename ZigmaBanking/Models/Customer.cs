namespace ZigmaBanking.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string CRN { get; set; } = string.Empty;
        // Added property so controller compiles
        public DateTime? LastLogin { get; set; }
        // Navigation property
        public string AccountNumber { get; set; } = string.Empty;
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}