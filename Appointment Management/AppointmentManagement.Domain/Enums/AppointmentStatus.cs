namespace AppointmentManagement.Domain.Enums;

public enum AppointmentStatus
{
    PendingConfirmation,
    RejectedByStaff,
    Confirmed,
    CancelledByCustomer,
    CancelledByStaff,
    CancelledBySystem
}
