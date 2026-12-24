using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.Repository;

public interface IStaffAccountRepository : IRowVersionRepository
{
    Task<Staff?> GetProfileByIdAsync(Guid id, CancellationToken ct);
    Task<Staff?> GetProfileByEmailAsync(string email, CancellationToken ct);
    Task<StaffAccountSettings?> GetSettingsAsync(Guid id, CancellationToken ct);
    Task AddProfileAsync(Staff staff, CancellationToken ct);
    Task AddSettingsAsync(StaffAccountSettings orgStaffSettings, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
