using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Application.Repository.Repositories.Base;

public interface IBaseRepository
{
    void SetOriginalRowVersion<T>(T entity, string rowVersion, CancellationToken ct) where T : class, IRowVersionUser;
    Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class;
}
