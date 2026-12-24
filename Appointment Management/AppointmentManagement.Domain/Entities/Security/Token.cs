using AppointmentManagement.Domain.Entities.Common;

namespace AppointmentManagement.Domain.Entities.Security;

public class Token : IRowVersionUser
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string TokenHash { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime RevokedAt { get; set; }
    public byte[] RowVersion { get; set; }
}
