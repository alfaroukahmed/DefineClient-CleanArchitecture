using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Entities;
using DefineClientClean.Entities;
using DefineClientClean.Infrastructure.Persistence;
using DefineClientClean.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DefineClientClean.Infrastructure.Repositories;

public class ExecutionRepository : IExecutionRepository
{
    private readonly AppDbContext _context;

    public ExecutionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Execution execution)
    {
        await _context.Executions.AddAsync(execution);
    }

    public async Task<IEnumerable<Execution>> GetAllAsync()
    {
        return await _context.Executions.ToListAsync();
    }

    public async Task<Execution?> GetByIdAsync(int id)
    {
        return await _context.Executions
            .FirstOrDefaultAsync(e => e.OrderId == id);
    }
}