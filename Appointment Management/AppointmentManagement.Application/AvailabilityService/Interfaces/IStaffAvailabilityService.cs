namespace AppointmentManagement.Application.AvailabilityService.Interfaces;

public interface IStaffAvailabilityService
{
    void GetAvailability();
    Task<bool> IsTimeslotAvailable(Guid companyId, Guid staffId, DateTime startTime, CancellationToken ct);
}
