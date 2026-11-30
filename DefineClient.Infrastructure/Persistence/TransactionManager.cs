using DefineClientClean.Application.Interfaces;

namespace DefineClientClean.Infrastructure.Persistence;

public class TransactionManager : ITransactionManager
{
    private readonly AppDbContext _context;

    public TransactionManager(AppDbContext context)
    {
        _context = context;
    }

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken)
    {
        await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database
                .CurrentTransaction
                .CommitAsync(cancellationToken);
        }
    }


    public async Task RollbackTransactionAsync(
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database
                .CurrentTransaction
                .RollbackAsync(cancellationToken);
        }
    }
    public async Task<int> SaveChangesAsync(
    CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}