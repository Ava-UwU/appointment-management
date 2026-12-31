using System.Data;
using AppointmentManagement.Application.Common.Interfaces;

namespace AppointmentManagement.Infrastructure.UnitOfWork;

public class TransactionScope : ITransactionScope
{
    private readonly IDbTransaction _transaction;
    private bool _commited;

    public TransactionScope(IDbTransaction transaction)
    {
        _transaction = transaction;
    }

    public async Task CommitAsync(CancellationToken ct)
    {
        // await _transaction.Commit(ct);
        // _commited = true;
    }
    
    public async ValueTask DisposeAsync()
    {
        try
        {
            // if (!_commited)
                // await _transaction.Rollback();
        }
        finally
        {
            // await _transaction.Dispose();
        }
    }
}
