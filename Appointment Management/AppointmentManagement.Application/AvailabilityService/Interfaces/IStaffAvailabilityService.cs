using AppointmentManagement.Application.AvailabilityService.Models;

namespace AppointmentManagement.Application.AvailabilityService.Interfaces;

public interface IStaffAvailabilityService
{
    Task<DayAvailabilityData[]?> GetAvailability(Guid companyId, Guid staffId, DateOnly date, CancellationToken ct);
    Task<DayAvailabilityData[]?> GetAvailability(Guid companyId, Guid staffId, DateOnly[] dates, CancellationToken ct);
    Task<bool> IsTimeslotAvailable(Guid companyId, Guid staffId, DateTime startTime, CancellationToken ct);
}
