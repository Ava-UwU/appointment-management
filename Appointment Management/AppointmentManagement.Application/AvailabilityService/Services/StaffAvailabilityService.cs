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
        if (regSch == null && overrideSch == null)
            return [];

        var offDay = overrideSch == null ? regSch.OffDay : overrideSch.OffDay;
        if (offDay)
            return [];

        ICollection<TimeSlot>? availableSlots;
        if (overrideSch == null)
            availableSlots = ApplyAppointments(regSch.Slots, apps);
        else
            availableSlots = ApplyAppointments(overrideSch.Slots, apps);

        if (availableSlots == null || availableSlots.Count == 0)
            return [];
    }

    private ICollection<TimeSlot>? ApplyAppointments(ICollection<TimeSlot>? sch, Appointment[]? apps)
    {
        if (sch == null || sch.Count == 0)
            return [];
        if (apps == null || apps.Length == 0)
            return sch;

        var data = new List<TimeSlot>();
        foreach (var ts in sch)
        {
            var lastFreeTime = apps.Where(a => a.Start >= ts.Start && a.Start <= ts.End).Last().End;
            if (lastFreeTime < ts.End)
            {
                data.Add(new TimeSlot()
                {
                    Start = lastFreeTime,
                    End = ts.End
                });
            }
        }

        return data;
    }
}
