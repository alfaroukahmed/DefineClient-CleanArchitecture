using DefineClientClean.Entities;

namespace DefineClientClean.Repositories
{
    public interface IExecutionRepository
    {
        Task<Execution?> GetByIdAsync(int id);

        Task<IEnumerable<Execution>> GetAllAsync();

        Task AddAsync(Execution execution);
    }
}