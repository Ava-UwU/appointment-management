using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Application.Repository.Base;

public interface IBaseRepository
{
    Task SetOriginalRowVersionAsync<T>(T entity, string rowVersion, CancellationToken ct)
        where T : class, IRowVersionUser;
    
    Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class;
    
    Task SaveAsync(CancellationToken ct);
}
