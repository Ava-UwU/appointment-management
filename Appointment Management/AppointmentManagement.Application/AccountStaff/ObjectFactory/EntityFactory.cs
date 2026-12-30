using AppointmentManagement.Domain.Entities.Schedules;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.ObjectFactory;

public static class EntityFactory
{
    public static WeeklySchedule CreateDefaultWeeklySchedule(Guid staffId, Guid companyId, DayOfWeek weekDay)
    {
        return new WeeklySchedule()
        {
            Id = Guid.NewGuid(),
            StaffId = staffId,
            CompanyId = companyId,
            WeekDay = weekDay
        };
    }

    public static OverrideSchedule CreateDefaultOverrideSchedule(Guid staffId, Guid companyId, DateOnly date,
        bool? offDay)
    {
        return new OverrideSchedule()
        {
            Id = Guid.NewGuid(),
            StaffId = staffId,
            CompanyId = companyId,
            Date = date,
            OffDay = offDay ?? false,
        };
    }
}
