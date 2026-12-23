using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface IOrgStaffAccountRepository
{
    Task<OrganizationStaff?> GetById(Guid id, CancellationToken ct);
    Task<OrganizationStaff?> GetByEmail(string email, CancellationToken ct);
    Task AddAsync(OrganizationStaff orgStaff, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
