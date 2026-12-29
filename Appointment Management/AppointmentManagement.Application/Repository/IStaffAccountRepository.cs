using AppointmentManagement.Application.Repository.Base;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface IStaffAccountRepository : IBaseRepository
{
    Task<Staff?> GetProfileByIdAsync(Guid staffId, CancellationToken ct);
    Task<Staff?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<StaffAccountSettings?> GetSettingsAsync(Guid staffId, CancellationToken ct);
    Task<bool> StaffExistsAsync(Guid staffId, CancellationToken ct);
    Task AddProfileAsync(Staff staff, CancellationToken ct);
    Task AddSettingsAsync(StaffAccountSettings staffSettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
