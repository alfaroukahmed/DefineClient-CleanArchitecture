using DefineClientClean.Enums;
using System;

namespace DefineClientClean.Entities

{
    public class Order
    {
        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public invoice? Invoice { get; set; }
        public int FilledQuantity { get; set; } = 0;
        
        public OrderType OrderType { get; set; }

       public decimal? LimitPrice { get; set; }

        public int ClientId { get; set; }   // FK

        public Client Client { get; set; }

        public ICollection<Execution> Executions { get; set; } = new List<Execution>();
    }
}