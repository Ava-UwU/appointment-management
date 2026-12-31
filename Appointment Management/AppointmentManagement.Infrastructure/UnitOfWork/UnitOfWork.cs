using AppointmentManagement.Application.Common.Interfaces;

namespace AppointmentManagement.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    // private readonly dbcontext;
    
    public Task<ITransactionScope> BeginTransactionAsync(CancellationToken ct)
    {
        // var transaction = await context.Db.BeginTransaction();
        // return new TransactionScope(transaction);
        throw new NotImplementedException();
    }

    public Task<int> SaveChangesAsync(CancellationToken ct)
    {
        // return context.saveChanges();
        throw new NotImplementedException();
    }

    public Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class
    {
        throw new NotImplementedException();
    }
}
