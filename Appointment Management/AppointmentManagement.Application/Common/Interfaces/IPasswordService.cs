namespace AppointmentManagement.Application.Common.Interfaces;

public interface IPasswordService
{
    string Hash(string password);
    bool VerifyHash(string password, string hashedPassword);
}
