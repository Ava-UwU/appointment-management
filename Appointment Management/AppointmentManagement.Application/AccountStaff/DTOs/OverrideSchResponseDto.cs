namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record OverrideSchResponseDto
{
    public OverrideSchResponseDto(Guid id, Guid companyId, bool offDay, DateOnly date, TimeOnly[] start, TimeOnly[] end)
    {
        Id = id;
        CompanyId = companyId;
        OffDay = offDay;
        Date = date;
        Start = start;
        End = end;
    }

    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public bool OffDay { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly[] Start { get; set; }
    public TimeOnly[] End { get; set; }
}
