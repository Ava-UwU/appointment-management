using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.Repository;

public interface ICompanyRepository : IBaseRepository
{
    Task<Company?> GetCompanyProfileAsync(Guid companyId, CancellationToken ct);
    Task<(Company, int)?> GetCompanyProfileWithStaffCountAsync(Guid companyId, CancellationToken ct);
    Task<Company[]?> GetStaffCompaniesAsync(Guid staffId, CancellationToken ct);
    Task<CompanySettings?> GetCompanySettingsAsync(Guid companyId, CancellationToken ct);
    Task<StaffCompanySettings?> GetStaffCompanySettingsAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task AddCompanyAsync(Company company, CancellationToken ct);
    Task AddCompanySettingsAsync(CompanySettings settings, CancellationToken ct);
    Task AddStaffCompanySettingsAsync(StaffCompanySettings staffCompanySettings, CancellationToken ct);
    Task DeleteCompanyAsync(Company company, CancellationToken ct);
    Task DeleteCompanySettingsAsync(Guid companyId, CancellationToken ct);
    Task DeleteStaffCompanySettingsAsync(Guid staffId, Guid companyId, CancellationToken ct);
}
