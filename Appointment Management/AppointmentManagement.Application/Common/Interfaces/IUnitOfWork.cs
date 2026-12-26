namespace AppointmentManagement.Application.Common.Interfaces;

public interface IUnitOfWork
{
    Task<ITransactionScope> BeginTransactionAsync(CancellationToken ct);
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class;
}
