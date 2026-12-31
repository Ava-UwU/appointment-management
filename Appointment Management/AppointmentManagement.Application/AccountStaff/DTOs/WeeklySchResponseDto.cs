using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record WeeklySchResponseDto
{
    public WeeklySchResponseDto(Guid id, Guid staffId, Guid companyId, DayOfWeek weekDay, TimeOnlyPairDto[] startEnds)
    {
        Id = id;
        StaffId = staffId;
        CompanyId = companyId;
        WeekDay = weekDay;
        StartEnds = startEnds;
    }

    public Guid Id { get; set; }
    public Guid StaffId { get; set; }
    public Guid CompanyId { get; set; }
    public DayOfWeek WeekDay { get; set; }
    public TimeOnlyPairDto[] StartEnds { get; set; }
}
