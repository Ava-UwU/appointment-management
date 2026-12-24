using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface ICustomerAccountRepository : IRowVersionRepository
{
    Task<Customer?> GetProfileByIdAsync(Guid id, CancellationToken ct);
    Task<Customer?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<CustomerAccountSettings?> GetSettingsAsync(Guid id, CancellationToken ct);
    Task AddProfileAsync(Customer customer, CancellationToken ct);
    Task AddSettingsAsync(CustomerAccountSettings customerSettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
