using DefineClientClean.Enums;

namespace DefineClientClean.OrdersDTOs
{
    public class OrderFilterDto
    {
        public int? ClientId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

       //[FromQuery(Name = "status")]
        public List<OrderStatus>? Status { get; set; }
        public decimal? Amount { get ; set; }
        public string? SortBy { get; set; } = "Newest";
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}