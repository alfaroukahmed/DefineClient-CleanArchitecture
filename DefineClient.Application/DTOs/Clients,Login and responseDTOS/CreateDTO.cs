namespace DefineClientClean.Clients_Login_and_responseDTOS
{
    public class CreateDTO
    {
        public required string Name { get; set; }

        public required string NationalId { get; set; }

        public required string Email { get; set; }
        //  public bool IsActive { get; set; }
        public decimal Balance { get; set; }
        public  string Password { get; set; }
       // public string Role { get; set; } = "User";

      //  public int RiskId { get; set; }
    }
}
