using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.AvailabilityService.Interfaces;
using AppointmentManagement.Application.AvailabilityService.Models;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Schedules;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AvailabilityService.Services;

public class StaffAvailabilityService : IStaffAvailabilityService
{
    private readonly IStaffSchRepository _staffSchRepo;
    private readonly IStaffAppointmentsRepository _staffAppRepo;

    public StaffAvailabilityService(IStaffSchRepository staffSchRepo, IStaffAppointmentsRepository staffAppRepo)
    {
        _staffSchRepo = staffSchRepo;
        _staffAppRepo = staffAppRepo;
    }

    public async Task<DayAvailabilityData[]?> GetAvailability(Guid companyId, Guid staffId, DateOnly date,
        CancellationToken ct)
    {
        // get normal sch => get override sch => get confirmed appointments => calculate
        var regSch = await _staffSchRepo.GetWeeklySchAsync(staffId, companyId, date.DayOfWeek, ct);
        var overrideSch = await _staffSchRepo.GetOverrideSchAsync(staffId, companyId, date, ct);
        var apps = await _staffAppRepo.GetAppointments(staffId, companyId, AppointmentStatus.Confirmed, ct);
        return GetAvailabilityData(regSch, overrideSch, apps);
    }

    public Task<DayAvailabilityData[]?> GetAvailability(Guid companyId, Guid staffId, DateOnly[] dates,
        CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsTimeslotAvailable(Guid companyId, Guid staffId, DateTime startTime, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    private DayAvailabilityData[]? GetAvailabilityData(WeeklySchedule? regSch, OverrideSchedule? overrideSch,
        Appointment[]? apps)
    {
        throw new NotImplementedException();
    }
}
