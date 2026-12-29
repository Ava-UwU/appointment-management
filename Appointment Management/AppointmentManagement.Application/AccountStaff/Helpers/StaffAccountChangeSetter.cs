using System.Text.Json;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountStaff.Helpers;

public class StaffAccountChangeSetter
{
    public void ApplyProfileChanges(Staff account, JsonDocument dto)
    {
        var root = dto.RootElement;
        if (root.TryGetProperty("name", out var nameProperty))
        {
            if (nameProperty.ValueKind == JsonValueKind.Null)
            {
                // log a warning
            }
            else
            {
                var s = nameProperty.GetString();
                if (string.IsNullOrWhiteSpace(s))
                {
                    // log a warning
                }

                else
                    account.Name = s;
            }
        }

        if (root.TryGetProperty("phone", out var phoneProperty))
        {
            if (phoneProperty.ValueKind == JsonValueKind.Null)
                account.Phone = "";
            else
            {
                var s = phoneProperty.GetString();
                if (string.IsNullOrWhiteSpace(s))
                {
                    // log a warning
                }

                else
                    account.Phone = s;
            }
        }

        if (root.TryGetProperty("email", out var emailProperty))
        {
            if (emailProperty.ValueKind == JsonValueKind.Null)
                account.Email = "";
            else
            {
                var s = emailProperty.GetString();
                if (string.IsNullOrWhiteSpace(s))
                {
                    // log a warning
                }

                else
                    account.Email = s;
            }
        }
    }

    public void ApplySettingsChanges(StaffAccountSettings settings, JsonDocument dto)
    {
        var root = dto.RootElement;
        if (root.TryGetProperty("sendEmail", out var sendEmailProp))
        {
            if (sendEmailProp.ValueKind == JsonValueKind.Null)
                settings.SendEmail = false;
            else
                settings.SendEmail = sendEmailProp.GetBoolean();
        }

        if (root.TryGetProperty("sendSms", out var sendSmsProp))
        {
            if (sendSmsProp.ValueKind == JsonValueKind.Null)
                settings.SendSms = false;
            else
                settings.SendSms = sendSmsProp.GetBoolean();
        }

        if (root.TryGetProperty("showEmail", out var showEmailProp))
        {
            if (showEmailProp.ValueKind == JsonValueKind.Null)
                settings.ShowEmail = false;
            else
                settings.ShowEmail = showEmailProp.GetBoolean();
        }

        if (root.TryGetProperty("showPhone", out var showPhoneProp))
        {
            if (showPhoneProp.ValueKind == JsonValueKind.Null)
                settings.ShowPhone = false;
            else
                settings.ShowPhone = showPhoneProp.GetBoolean();
        }
        
        if (root.TryGetProperty("visibleToCustomers", out var visibleToCustomersProp))
        {
            if (visibleToCustomersProp.ValueKind == JsonValueKind.Null)
                settings.VisibleToCustomers = false;
            else
                settings.VisibleToCustomers = visibleToCustomersProp.GetBoolean();
        }
        
        if (root.TryGetProperty("visibleToCompanies", out var visibleToCompaniesProp))
        {
            if (visibleToCompaniesProp.ValueKind == JsonValueKind.Null)
                settings.VisibleToCompanies = false;
            else
                settings.VisibleToCompanies = visibleToCompaniesProp.GetBoolean();
        }

        if (root.TryGetProperty("canBeAddedToCompany", out var canBeAddedToCompanyProp))
        {
            if (canBeAddedToCompanyProp.ValueKind == JsonValueKind.Null)
                settings.CanBeAddedToCompany = false;
            else
                settings.CanBeAddedToCompany = canBeAddedToCompanyProp.GetBoolean();
        }
    }

    public void ApplySettingsChanges(StaffCompanySettings settings, JsonDocument dto)
    {
        var root = dto.RootElement;
        if (root.TryGetProperty("sendEmail", out var sendEmailProp))
        {
            if (sendEmailProp.ValueKind == JsonValueKind.Null)
                settings.SendEmail = false;
            else
                settings.SendEmail = sendEmailProp.GetBoolean();
        }

        if (root.TryGetProperty("sendSms", out var sendSmsProp))
        {
            if (sendSmsProp.ValueKind == JsonValueKind.Null)
                settings.SendSms = false;
            else
                settings.SendSms = sendSmsProp.GetBoolean();
        }

        if (root.TryGetProperty("showEmail", out var showEmailProp))
        {
            if (showEmailProp.ValueKind == JsonValueKind.Null)
                settings.ShowEmail = false;
            else
                settings.ShowEmail = showEmailProp.GetBoolean();
        }

        if (root.TryGetProperty("showPhone", out var showPhoneProp))
        {
            if (showPhoneProp.ValueKind == JsonValueKind.Null)
                settings.ShowPhone = false;
            else
                settings.ShowPhone = showPhoneProp.GetBoolean();
        }
    }
}
