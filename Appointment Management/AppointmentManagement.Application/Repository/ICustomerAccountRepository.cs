using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface ICustomerAccountRepository
{
    Task<Customer?> GetById(Guid id, CancellationToken ct);
    Task<Customer?> GetByEmail(string email, CancellationToken ct);
    Task AddAsync(Customer customer, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
