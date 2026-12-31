using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record OverrideSchResponseDto
{
    public OverrideSchResponseDto(Guid id, Guid companyId, bool offDay, DateOnly date, TimeOnlyPairDto[] startEnds)
    {
        Id = id;
        CompanyId = companyId;
        OffDay = offDay;
        Date = date;
        StartEnds = startEnds;
    }

    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public bool OffDay { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnlyPairDto[] StartEnds { get; set; }
}
