using System.Collections.Generic;

namespace ZigmaBanking.Models

{

    public class Account

    {

        public int AccountId { get; set; }

        // Kept your existing properties

        public string AccountName { get; set; } = string.Empty;

        public string BranchName { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Balance { get; set; }

        // Added property so controller compiles

        public string AccountNumber { get; set; } = string.Empty;

        // Foreign key

        public int CustomerId { get; set; }

        // Navigation

        public Customer Customer { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    }

}
