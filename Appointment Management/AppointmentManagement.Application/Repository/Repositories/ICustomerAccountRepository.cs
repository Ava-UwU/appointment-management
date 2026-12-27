using AppointmentManagement.Application.Repository.Repositories.Base;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository.Repositories;

public interface ICustomerAccountRepository : IBaseRepository
{
    Task<Customer?> GetProfileByIdAsync(Guid customerId, CancellationToken ct);
    Task<Customer?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<CustomerAccountSettings?> GetSettingsAsync(Guid customerId, CancellationToken ct);
    Task AddProfileAsync(Customer customer, CancellationToken ct);
    Task AddSettingsAsync(CustomerAccountSettings customerSettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
