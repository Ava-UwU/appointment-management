using AppointmentManagement.Application.Repository.Repositories.Base;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository.Repositories;

public interface IStaffAccountRepository : IBaseRepository
{
    Task<Staff?> GetProfileByIdAsync(Guid staffId, CancellationToken ct);
    Task<Staff?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<StaffAccountSettings?> GetSettingsAsync(Guid staffId, CancellationToken ct);
    Task<StaffCompanySettings?> GetCompanySettingsAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task AddProfileAsync(Staff staff, CancellationToken ct);
    Task AddSettingsAsync(StaffAccountSettings staffSettings, CancellationToken ct);
    Task AddCompanySettingsAsync(StaffCompanySettings staffCompanySettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
