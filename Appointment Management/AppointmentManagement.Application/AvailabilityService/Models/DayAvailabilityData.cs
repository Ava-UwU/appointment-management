using AppointmentManagement.Application.Common.DTOs;

namespace AppointmentManagement.Application.AvailabilityService.Models;

public record DayAvailabilityData
{
    public DayAvailabilityData(Guid companyId, Guid staffId, bool offDay, DateTimePairDto[]? startEnds)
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
