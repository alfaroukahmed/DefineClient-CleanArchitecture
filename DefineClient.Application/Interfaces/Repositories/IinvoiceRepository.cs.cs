using DefineClientClean.Entities;

namespace DefineClientClean.Repositories
{
    public interface IinvoiceRepository
    {
        Task AddAsync(invoice invoice);
    }
}