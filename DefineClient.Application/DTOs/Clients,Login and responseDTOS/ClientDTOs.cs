namespace DefineClientClean.DTOs
{
    public class ClientDTO
    {
        public int ClientId { get; set; }
        public required string Name { get; set; }

        public required string NationalId { get; set; }

        public required string Email { get; set; }


        public decimal Balance { get; set; }

       public bool IsActive { get; set; }

        public  string Password { get; set; }

      public string Role { get; set; } = "client";

        public int RiskId { get; set; }
    }
}