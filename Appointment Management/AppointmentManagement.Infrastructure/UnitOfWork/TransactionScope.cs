using AppointmentManagement.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace AppointmentManagement.Infrastructure.UnitOfWork;

public class TransactionScope : ITransactionScope
{
    private readonly IDbContextTransaction _transaction;
    private bool _committed;

    public TransactionScope(IDbContextTransaction transaction)
    {
        _transaction = transaction;
    }

    public async Task CommitAsync(CancellationToken ct)
    {
        await _transaction.CommitAsync(ct);
        _committed = true;
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (!_committed)
                await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
        }
    }
}
