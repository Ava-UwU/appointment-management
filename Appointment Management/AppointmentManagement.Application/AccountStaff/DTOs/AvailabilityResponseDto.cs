using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AccountStaff.DTOs;

public record AvailabilityResponseDto
{
    public AvailabilityResponseDto(Guid companyId, Guid staffId, bool offDay, DateTimePairDto[]? startEnds)
    {
        CompanyId = companyId;
        StaffId = staffId;
        OffDay = offDay;
        StartEnds = startEnds;
    }

    public Guid CompanyId { get; set; }
    public Guid StaffId { get; set; }
    public bool OffDay { get; set; }
    public DateTimePairDto[]? StartEnds { get; set; } = [];
}
