namespace DefineClientClean.ExcutionDTOs
{
    public class excutedto
    {
        public int ExecutionId { get; set; }
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime ExecutedAt { get; set; }

    }

}
