using DefineClientClean.Enums;

namespace DefineClientClean.DTOs
{
    public class CreateOrders
        {
      //  public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public OrderType OrderType { get; set; }

        public decimal? LimitPrice { get; set; }


    }
    }

