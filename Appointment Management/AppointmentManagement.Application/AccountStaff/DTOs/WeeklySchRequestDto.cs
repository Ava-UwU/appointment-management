using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record WeeklySchRequestDto
{
    public Guid CompanyId { get; set; }
    public WeekDay[] WeekDays { get; set; } = Array.Empty<WeekDay>();
    public bool AllWeek { get; set; }
}
