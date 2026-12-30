using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AvailabilityService.Models;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Domain.Entities.Company;
using AppointmentManagement.Domain.Entities.Schedules;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountStaff.ObjectFactory;

public static class DtoFactory
{
    public static ProfileResponseDto CreateDtoFromEntity(Staff entity)
    {
        return new ProfileResponseDto(entity.Name, entity.Email, entity.Phone);
    }

    public static AccountSettingsResponseDto CreateDtoFromEntity(StaffAccountSettings entity)
    {
        return new AccountSettingsResponseDto(entity.SendEmail, entity.SendSms, entity.ShowEmail, entity.ShowPhone,
            entity.VisibleToCustomers, entity.VisibleToCompanies, entity.CanBeAddedToCompany);
    }

    public static CompanySettingsResponseDto CreateDtoFromEntity(StaffCompanySettings entity)
    {
        return new CompanySettingsResponseDto(entity.SendEmail, entity.SendSms, entity.ShowEmail, entity.ShowPhone);
    }

    public static WeeklySchResponseDto CreateDtoFromEntity(WeeklySchedule entity)
    {
        var starts = entity.Slots.Select(a => a.Start).ToArray();
        var ends = entity.Slots.Select(a => a.End).ToArray();
        return new WeeklySchResponseDto(entity.Id, entity.StaffId, entity.CompanyId, entity.WeekDay, starts, ends);
    }

    public static OverrideSchResponseDto CreateDtoFromEntity(OverrideSchedule entity)
    {
        var starts = entity.Slots.Select(a => a.Start).ToArray();
        var ends = entity.Slots.Select(a => a.End).ToArray();
        return new OverrideSchResponseDto(entity.Id, entity.CompanyId, entity.OffDay, entity.Date, starts, ends);
    }

    public static CompanyProfileResponseDto CreateDtoFromEntity(Company company)
    {
        return new CompanyProfileResponseDto(company.Name, company.Description, company.Staff.Count);
    }

    public static AvailabilityResponseDto CreateDtoFromEntity(DayAvailabilityData data)
    {
        return new AvailabilityResponseDto(data.CompanyId, data.StaffId, data.OffDay, data.Start.ToArray(),
            data.End.ToArray());
    }
}
