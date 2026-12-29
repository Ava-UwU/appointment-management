using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Company;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface IStaffAccountRepository : IBaseRepository
{
    Task<Staff?> GetProfileByIdAsync(Guid staffId, CancellationToken ct);
    Task<Staff?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<StaffAccountSettings?> GetSettingsAsync(Guid staffId, CancellationToken ct);
    Task<StaffCompanySettings?> GetCompanySettingsAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task<Company?> GetCompanyProfileAsync(Guid companyId, CancellationToken ct);
    Task<Company[]?> GetStaffCompaniesAsync(Guid staffId, CancellationToken ct);
    Task<StaffRole?> GetStaffCompanyRoleAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task<bool> StaffExistsAsync(Guid staffId, CancellationToken ct);
    Task AddProfileAsync(Staff staff, CancellationToken ct);
    Task AddSettingsAsync(StaffAccountSettings staffSettings, CancellationToken ct);
    Task AddCompanySettingsAsync(StaffCompanySettings staffCompanySettings, CancellationToken ct);
    Task DeleteStaffCompanyRoleAsync(StaffRole role, CancellationToken ct);
    Task DeleteStaffCompanySettingsAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
