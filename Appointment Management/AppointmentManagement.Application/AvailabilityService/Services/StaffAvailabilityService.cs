using AppointmentManagement.Application.AvailabilityService.Interfaces;
using AppointmentManagement.Application.AvailabilityService.Models;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Appointments;
using AppointmentManagement.Domain.Entities.Schedules;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AvailabilityService.Services;

public class StaffAvailabilityService : IStaffAvailabilityService
{
    private readonly IStaffSchAppointmentRepository _schAppRepo;

    public StaffAvailabilityService(IStaffSchAppointmentRepository schAppRepo)
    {
        _schAppRepo = schAppRepo;
    }

    public async Task<DayAvailabilityData?> GetAvailability(Guid companyId, Guid staffId, DateOnly date,
        CancellationToken ct)
    {
        var agg = await _schAppRepo.GetScheduleAppointmentAsync(staffId, companyId, date, AppointmentStatus.Confirmed,
            ct);
        if (agg == null)
            return new DayAvailabilityData(companyId, staffId, true, null);

        return GetAvailabilityData(agg.WeeklySchedule, agg.OverrideSchedule, agg.Appointments, date);
    }

    public async Task<DayAvailabilityData?[]?> GetAvailability(Guid companyId, Guid staffId, DateOnly[] dates,
        CancellationToken ct)
    {
        var aggArr =
            await _schAppRepo.GetScheduleAppointmentAsync(companyId, staffId, dates, AppointmentStatus.Confirmed, ct);
        if (aggArr == null || aggArr.Length == 0)
            return dates.Select(a => new DayAvailabilityData(companyId, staffId, true, null)).ToArray();

        var data = new DayAvailabilityData?[aggArr.Length];
        for (int i = 0; i < aggArr.Length; i++)
        {
            data[i] = GetAvailabilityData(aggArr[i].WeeklySchedule, aggArr[i].OverrideSchedule, aggArr[i].Appointments,
                dates[i]);
        }

        return data;
    }

    public async Task<bool> IsTimeslotAvailable(Guid companyId, Guid staffId, DateTime startTime, CancellationToken ct)
    {
        var availability = await GetAvailability(companyId, staffId, DateOnly.FromDateTime(startTime), ct);
        if (availability == null || availability.OffDay || availability.StartEnds?.Length == 0)
            return false;

        return availability.StartEnds.Any(a => startTime >= a.Start && startTime < a.End);
    }

    private DayAvailabilityData? GetAvailabilityData(WeeklySchedule? regSch, OverrideSchedule? overrideSch,
        Appointment?[]? apps, DateOnly date)
    {
        if (regSch == null && overrideSch == null)
            return null;

        var companyId = regSch?.CompanyId ?? overrideSch.CompanyId;
        var staffId = regSch?.StaffId ?? overrideSch.StaffId;
        var offDay = overrideSch == null ? regSch.OffDay : overrideSch.OffDay;
        if (offDay)
            return new DayAvailabilityData(companyId, staffId, true, null);

        ICollection<Timeslot>? availableSlots;
        if (overrideSch == null)
            availableSlots = ApplyAppointments(regSch.Slots, regSch.Id, apps);
        else
            availableSlots = ApplyAppointments(overrideSch.Slots, overrideSch.Id, apps);

        if (availableSlots == null || availableSlots.Count == 0)
            return new DayAvailabilityData(companyId, staffId, false, null);

        return GenerateData(companyId, staffId, availableSlots, date);
    }

    private ICollection<Timeslot>? ApplyAppointments(ICollection<Timeslot>? sch, Guid scheduleId, Appointment?[]? apps)
    {
        if (sch == null || sch.Count == 0)
            return [];
        if (apps == null || apps.Length == 0)
            return sch;

        var data = new List<Timeslot>();
        foreach (var ts in sch)
        {
            var lastAppointment = apps.Where(a =>
                    a != null && TimeOnly.FromDateTime(a.Start) >= ts.Start && TimeOnly.FromDateTime(a.Start) < ts.End)
                .MaxBy(a => a.Start);

            if (lastAppointment == null)
            {
                data.Add(new Timeslot(scheduleId)
                {
                    Start = ts.Start,
                    End = ts.End
                });
            }

            else if (TimeOnly.FromDateTime(lastAppointment.End) < ts.End)
            {
                data.Add(new Timeslot(scheduleId)
                {
                    Start = TimeOnly.FromDateTime(lastAppointment.End),
                    End = ts.End
                });
            }
        }

        return data;
    }

    private DayAvailabilityData? GenerateData(Guid companyId, Guid staffId, ICollection<Timeslot> availableSlots,
        DateOnly date)
    {
        var i = 0;
        var startEnds = new DateTimePairDto[availableSlots.Count];
        foreach (var ts in availableSlots)
        {
            startEnds[i] = new DateTimePairDto(date.ToDateTime(ts.Start), date.ToDateTime(ts.End));
            i++;
        }

        return new DayAvailabilityData(companyId, staffId, false, startEnds);
    }
}
