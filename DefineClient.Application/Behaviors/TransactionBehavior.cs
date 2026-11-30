using DefineClientClean.Application.Interfaces;
using MediatR;

namespace DefineClientClean.Application.Behaviors;

public class TransactionBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ITransactionManager _transactionManager;

    public TransactionBehavior(
        ITransactionManager transactionManager)
    {
        _transactionManager = transactionManager;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        await _transactionManager.BeginTransactionAsync(
            cancellationToken);

        try
        {
            var response = await next();

            await _transactionManager.CommitTransactionAsync(
                cancellationToken);

            return response;
        }
        catch
        {
            await _transactionManager.RollbackTransactionAsync(
                cancellationToken);

            throw;
        }
    }
}