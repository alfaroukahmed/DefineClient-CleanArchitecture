namespace DefineClientClean.Entities
{
    public class Risk
    {
        public int RiskId { get; set; }
        public string Value { get; set; }

        public ICollection<Client> Clients { get; set; } = new List<Client>();
    }
}