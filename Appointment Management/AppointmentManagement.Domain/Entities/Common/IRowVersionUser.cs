namespace AppointmentManagement.Domain.Entities.Common;

public interface IRowVersionUser
{
    public byte[] RowVersion { get; set; }
}
