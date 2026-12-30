using AppointmentManagement.Application.AvailabilityService.Interfaces;

namespace AppointmentManagement.Application.AvailabilityService.Services;

public class StaffAvailabilityService : IStaffAvailabilityService
{
    public void GetAvailability()
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsTimeslotAvailable(Guid companyId, Guid staffId, DateTime startTime, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
