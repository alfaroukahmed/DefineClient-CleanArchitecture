namespace DefineClientClean.Entities{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string Token { get; set; } = string.Empty;

        public DateTime Expiration { get; set; }

        public bool IsRevoked { get; set; } = false;

        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;
    }
}