using DefineClientClean.DTOs;

public class ClientProfileWithOrdersDto
{
    public int ClientId { get; set; }
    public string Name { get; set; }
    public string NationalId { get; set; }
    public string Email { get; set; }
    public decimal Balance { get; set; }
    public bool IsActive { get; set; }
    public string? Password { get; set; }
    public string Role { get; set; }
    public int RiskId { get; set; }

    public IEnumerable<OrderDto> Orders { get; set; } = new List<OrderDto>();
}