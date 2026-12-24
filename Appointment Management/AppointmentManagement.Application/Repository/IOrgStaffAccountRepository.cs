using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface IOrgStaffAccountRepository : IRowVersionRepository
{
    Task<OrganizationStaff?> GetProfileByIdAsync(Guid id, CancellationToken ct);
    Task<OrganizationStaff?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<OrganizationStaffAccountSettings?> GetSettingsAsync(Guid id, CancellationToken ct);
    Task AddProfileAsync(OrganizationStaff organizationStaff, CancellationToken ct);
    Task AddSettingsAsync(OrganizationStaffAccountSettings orgStaffSettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
