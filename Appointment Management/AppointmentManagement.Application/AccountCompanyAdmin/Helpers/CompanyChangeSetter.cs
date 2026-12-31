using System.Text.Json;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Entities.Settings;

namespace AppointmentManagement.Application.AccountCompanyAdmin.Helpers;

public class CompanyChangeSetter
{
    public void ApplyChanges(Company entity, JsonDocument dto)
    {
        var root = dto.RootElement;
        if (root.TryGetProperty("name", out var nameProp))
        {
            if (nameProp.ValueKind != JsonValueKind.Null)
            {
                var s = nameProp.GetString();
                if (!string.IsNullOrWhiteSpace(s))
                    entity.Name = s;
            }
        }

        if (root.TryGetProperty("description", out var descriptionProp))
        {
            if (descriptionProp.ValueKind == JsonValueKind.Null)
                entity.Description = "";
            else
            {
                var s = descriptionProp.GetString();
                if (!string.IsNullOrWhiteSpace(s))
                    entity.Description = s;
            }
        }
    }

    public void ApplyChanges(CompanySettings entity, JsonDocument dto)
    {
        var root = dto.RootElement;
        if (root.TryGetProperty("visibleToCustomers", out var visibleProp))
        {
            if (visibleProp.ValueKind == JsonValueKind.Null)
                entity.VisibleToCustomers = false;
            else
                entity.VisibleToCustomers = visibleProp.GetBoolean();
        }
    }
}
