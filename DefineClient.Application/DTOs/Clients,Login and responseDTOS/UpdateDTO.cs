namespace DefineClientClean.Clients_Login_and_responseDTOS
{
    public class UpdateDTO
    {
        public required string Name { get; set; }

        public required string NationalId { get; set; }

        public required string Email { get; set; }
        public bool IsActive { get; set; }

        public string Role { get; set; } = "User";

        public int RiskId { get; set; }
    }
}
