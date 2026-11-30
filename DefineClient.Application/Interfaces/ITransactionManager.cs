namespace DefineClientClean.Application.Interfaces;

public interface ITransactionManager
{
    Task BeginTransactionAsync(
        CancellationToken cancellationToken);

    Task CommitTransactionAsync(
        CancellationToken cancellationToken);
    
    Task RollbackTransactionAsync(
        CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(
       CancellationToken cancellationToken);
}