using DefineClientClean.Enums;

namespace DefineClientClean.DTOs
{
    public class OrderDto
    {
        public int ClientId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int FilledQuantity { get; set; }
        
    }
}
