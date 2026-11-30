namespace DefineClientClean.Entities
{
    public class invoice
    {
        public int invoiceId { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public decimal TradeValue { get; set; }

        public decimal Commission { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
