using AppointmentManagement.Application.Repository.Aggregates;
using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Company;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.Repository;

public interface ICompanyRepository : IBaseRepository
{
    Task<Company?> GetCompanyAsync(Guid companyId, CancellationToken ct);
    Task<CompanySettings?> GetCompanySettingsAsync(Guid companyId, CancellationToken ct);
    Task<StaffRole?> GetCompanyRole(Guid adminId, Guid companyId, CancellationToken ct);
    Task<StaffRoleAgg[]?> GetCompanyStaffAsync(Guid companyId, CancellationToken ct);
    Task<bool> RoleExists(Guid staffId, Guid companyId, CancellationToken ct);
    Task AddCompanyAsync(Company company, CancellationToken ct);
    Task AddCompanySettingsAsync(CompanySettings settings, CancellationToken ct);
    Task AddCompanyRoleAsync(StaffRole role, CancellationToken ct);
    Task DeleteCompanyAsync(Company company, CancellationToken ct);
    Task DeleteCompanySettingsAsync(Guid companyId, CancellationToken ct);
    Task DeleteCompanyRoleAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task DeleteCompanyRolesAsync(Company company, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
