namespace DefineClientClean.Entities;

public class Execution
    {
        public int ExecutionId { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    }


