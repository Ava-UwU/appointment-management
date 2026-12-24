using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record WeeklySchResponseDto
{
    public WeeklySchResponseDto(Guid id, Guid companyId, WeekDay weekDay, TimeOnly start, TimeOnly end)
    {
        Id = id;
        CompanyId = companyId;
        WeekDay = weekDay;
        Start = start;
        End = end;
    }

    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly Start { get; set; }
    public TimeOnly End { get; set; }
}
