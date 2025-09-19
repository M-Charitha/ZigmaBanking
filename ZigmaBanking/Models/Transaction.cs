namespace ZigmaBanking.Models
{
    public class Transaction
    {
       
        public int TransactionId { get; set; }
        public DateTime Date { get; set; }= DateTime.UtcNow;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;



    }
}
