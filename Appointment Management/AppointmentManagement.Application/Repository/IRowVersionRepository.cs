using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Application.Repository;

public interface IRowVersionRepository
{
    void SetOriginalRowVersion<T>(T entity, string rowVersion, CancellationToken ct) where T : class, IRowVersionUser;
}
