using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AccountStaff.Helpers;
using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.AccountStaff.ObjectFactory;
using AppointmentManagement.Application.AvailabilityService.Interfaces;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Schedules;
using Microsoft.Extensions.Logging;

namespace AppointmentManagement.Application.AccountStaff.Services;

public class StaffSchedules : IStaffSchedules
{
    private readonly IStaffSchRepository _repo;
    private IStaffAvailabilityService _availabilityService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StaffSchedules> _logger;

    public StaffSchedules(IStaffSchRepository repo, IStaffAvailabilityService availabilityService,
        IUnitOfWork unitOfWork, ILogger<StaffSchedules> logger)
    {
        _repo = repo;
        _availabilityService = availabilityService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<AvailabilityResponseDto[]>> GetAvailabilityForDayAsync(Guid staffId,
        AvailabilityRequestDto dto, CancellationToken ct)
    {
        var data = await _availabilityService.GetAvailability(staffId, dto.CompanyId, dto.Dates, ct);
        if (data == null || data.Length == 0)
            return ApiResponse<AvailabilityResponseDto[]>.Ok([]);

        var responseDtos = data.Where(a => a != null).Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<AvailabilityResponseDto[]>.Ok(responseDtos);
    }

    public async Task<ApiResponse<WeeklySchResponseDto[]>> GetWeeklySchAsync(Guid staffId, WeeklySchRequestDto dto,
        CancellationToken ct)
    {
        WeeklySchedule[]? slots;
        if (dto.AllWeek.HasValue && dto.AllWeek.Value)
            slots = await _repo.GetWeeklySchAllWithTimeslotsAsync(staffId, dto.CompanyId, ct);
        else
            slots = await _repo.GetWeeklySchArrWithTimeslotsAsync(staffId, dto.CompanyId, dto.WeekDays, ct);

        if (slots == null || slots.Length == 0)
            return ApiResponse<WeeklySchResponseDto[]>.Ok([]);

        var dtoArr = slots.Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<WeeklySchResponseDto[]>.Ok(dtoArr);
    }

    public async Task<ApiResponse<WeeklySchResponseDto>> UpdateWeeklySchAsync(Guid staffId, SetWeeklySchRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        var merger = new TimeSlotMerger();
        var timeslots = merger.Merge(dto.StartEnds, out var errorMessage);
        if (errorMessage != null)
            _logger.LogError(errorMessage);

        var sch = await _repo.GetWeeklySchWithTimeslotsAsync(staffId, dto.CompanyId, dto.WeekDay, ct);
        var addSch = false;
        if (sch == null)
        {
            if (timeslots == null || timeslots.Length == 0)
                return ApiResponse<WeeklySchResponseDto>.Ok(null);

            sch = EntityFactory.CreateDefaultWeeklySchedule(staffId, dto.CompanyId, dto.WeekDay);
            addSch = true;
        }

        if (!addSch)
            await _repo.SetOriginalRowVersionAsync(sch, rowVersion, ct);
        SetTimeslotSchId(timeslots, sch.Id);
        var succeeded = false;
        try
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            if (addSch)
                await _repo.AddWeeklyScheduleAsync(sch, ct);
            var oldSlots = sch.Slots;
            await _repo.RemoveTimeslotsAsync(oldSlots, ct);
            sch.Slots.Clear();
            sch.Slots = timeslots ?? [];
            await _repo.AddTimeslotsAsync(sch.Slots, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded && !addSch)
                await _repo.ReloadEntityAsync(sch, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(sch);
        return ApiResponse<WeeklySchResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<OverrideSchResponseDto[]>> GetOverrideSchAsync(Guid staffId,
        OverrideSchRequestDto dto, CancellationToken ct)
    {
        var slots = await _repo.GetOverrideSchWithTimeslotsAsync(staffId, dto.CompanyId, dto.Dates, ct);
        if (slots == null || slots.Length == 0)
            return ApiResponse<OverrideSchResponseDto[]>.Ok([]);

        var dtoArr = slots.Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<OverrideSchResponseDto[]>.Ok(dtoArr);
    }

    public async Task<ApiResponse<OverrideSchResponseDto>> UpdateOverrideSchAsync(Guid staffId,
        SetOverrideSchRequestDto dto, string rowVersion, CancellationToken ct)
    {
        var merger = new TimeSlotMerger();
        TimeSlot[]? timeslots;
        if (dto.OffDay.HasValue && dto.OffDay.Value)
            timeslots = null;
        else
        {
            timeslots = merger.Merge(dto.StartEnds, out var errorMessage);
            if (errorMessage != null)
                _logger.LogError(errorMessage);
        }

        var sch = await _repo.GetOverrideSchWithTimeslotsAsync(staffId, dto.CompanyId, dto.Date, ct);
        var addSch = false;
        if (sch == null)
        {
            if (timeslots == null || timeslots.Length == 0)
                return ApiResponse<OverrideSchResponseDto>.Ok(null);

            sch = EntityFactory.CreateDefaultOverrideSchedule(staffId, dto.CompanyId, dto.Date, dto.OffDay);
            addSch = true;
        }

        if (!addSch)
            await _repo.SetOriginalRowVersionAsync(sch, rowVersion, ct);
        SetTimeslotSchId(timeslots, sch.Id);
        var succeeded = false;
        try
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            if (addSch)
                await _repo.AddOverrideScheduleAsync(sch, ct);
            var oldSlots = sch.Slots;
            await _repo.RemoveTimeslotsAsync(oldSlots, ct);
            sch.Slots.Clear();
            sch.Slots = timeslots ?? [];
            await _repo.AddTimeslotsAsync(sch.Slots, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded && !addSch)
                await _repo.ReloadEntityAsync(sch, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(sch);
        return ApiResponse<OverrideSchResponseDto>.Ok(responseDto);
    }

    private void SetTimeslotSchId(TimeSlot[]? timeslots, Guid schId)
    {
        if (timeslots == null || timeslots.Length == 0)
            return;

        foreach (var slot in timeslots)
            slot.ScheduleId = schId;
    }
}
