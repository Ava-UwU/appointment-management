using AppointmentManagement.Application.Repository.Aggregates;
using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Companies;

namespace AppointmentManagement.Application.Repository;

public interface IRoleRepository : IBaseRepository
{
    Task<StaffRole?> GetRoleAsync(Guid adminId, Guid companyId, CancellationToken ct);
    Task<StaffRoleAgg[]?> GetCompanyStaffRoleAsync(Guid companyId, CancellationToken ct);
    Task AddRoleAsync(StaffRole role, CancellationToken ct);
    Task DeleteRoleAsync(StaffRole role, CancellationToken ct);
    Task DeleteRoleAsync(Guid staffId, Guid companyId, CancellationToken ct);
    Task DeleteAllRolesAsync(Company company, CancellationToken ct);
    Task<bool> RoleExists(Guid staffId, Guid companyId, CancellationToken ct);
}
