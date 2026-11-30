namespace DefineClientClean.Entities
{


    public class Client
    {
        public int ClientId { get; set; }

        public required string Name { get; set; }

        public string NationalId { get; set; }

        public required string Email { get; set; } = string.Empty;

        public decimal Balance { get; set; }

        public bool isactive { get; set; } = true;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Client";

        public int RiskId { get; set; }

        public Risk Risk { get; set; }

        public ICollection<RefreshToken> RefreshTokens { get; set; }
        = new List<RefreshToken>();


        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}