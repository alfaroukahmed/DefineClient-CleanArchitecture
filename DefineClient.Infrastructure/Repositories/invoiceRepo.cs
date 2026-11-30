using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Entities;
using DefineClientClean.Infrastructure.Persistence;
using DefineClientClean.Repositories;

namespace DefineClientClean.Infrastructure.Repositories;

public class InvoiceRepository : IinvoiceRepository
{
    private readonly AppDbContext _context;

    public InvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(invoice invoice)
    {
        await _context.Invoices.AddAsync(invoice);

    }
}