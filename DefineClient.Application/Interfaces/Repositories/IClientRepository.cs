using DefineClientClean.Entities;

namespace DefineClientClean.Repositories
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllAsync();

        Task<Client?> GetByIdAsync(int id);

        Task<Client> AddAsync(Client client);

        Task UpdateAsync(Client client);

        Task SoftDeleteAsync(Client client );

        Task<Client> EmailExistsAsync(string email);
        Task<bool> NationalIdExistsAsync(string nationalId);
    }
}