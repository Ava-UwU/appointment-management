namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record AvailabilityResponseDto
{
    public Guid CompanyId { get; set; }
    public bool OffDay { get; set; }
    public DateTime[] Start { get; set; } = [];
    public DateTime[] End { get; set; } = [];
}
