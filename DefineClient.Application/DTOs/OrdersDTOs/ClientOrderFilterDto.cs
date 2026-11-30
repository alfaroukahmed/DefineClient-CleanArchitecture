using DefineClientClean.Enums;

namespace DefineClientClean.Application.DTOs;

public class ClientOrderFilterDto

{
  

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        //[FromQuery(Name = "status")]
        public List<OrderStatus>? Status { get; set; }
        public decimal? Amount { get; set; }
        public string? SortBy { get; set; } = "Newest";
        public int? Cursor { get; set; }


}

