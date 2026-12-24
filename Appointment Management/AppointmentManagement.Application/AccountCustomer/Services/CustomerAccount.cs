using System.Text.Json;
using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Application.AccountCustomer.Interfaces;
using AppointmentManagement.Application.AccountCustomer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;

namespace AppointmentManagement.Application.AccountCustomer.Services;

public class CustomerAccount : ICustomerAccount
{
    private readonly ICustomerAccountRepository _accountRepo;
    private readonly IPasswordService _passwordService;

    public CustomerAccount(ICustomerAccountRepository accountRepo, IPasswordService passwordService)
    {
        _accountRepo = accountRepo;
        _passwordService = passwordService;
    }

    public async Task<ApiResponse<CustomerProfileResponseDto>> GetProfileAsync(Guid customerId, CancellationToken ct)
    {
        var account = await _accountRepo.GetProfileByIdAsync(customerId, ct);
        if (account == null)
        {
            var errors = new[]
            {
                new ApiError("404", "Account not found")
            };
            return ApiResponse<CustomerProfileResponseDto>.Fail(errors);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<CustomerProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CustomerAccountSettingsResponseDto>> GetAccountSettingsAsync(Guid customerId,
        CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
            throw new UserAccountSettingNotFound();

        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CustomerAccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CustomerProfileResponseDto>> UpdateProfileAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        var account = await _accountRepo.GetProfileByIdAsync(customerId, ct);
        if (account == null)
        {
            var errors = new[]
            {
                new ApiError("404", "Account not found")
            };
            return ApiResponse<CustomerProfileResponseDto>.Fail(errors);
        }

        _accountRepo.SetOriginalRowVersion(account, rowVersion, ct);
        ApplyProfileChanges(account, dto);

        try
        {
            await _accountRepo.SaveAsync(ct);
        }
        catch (Exception e)
        {
            var dbErrors = new[]
            {
                new ApiError("500", "Database error")
            };
            return ApiResponse<CustomerProfileResponseDto>.Fail(dbErrors);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<CustomerProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CustomerAccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid customerId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
            throw new UserAccountSettingNotFound();

        _accountRepo.SetOriginalRowVersion(settings, rowVersion, ct);
        ApplySettingsChanges(settings, dto);

        try
        {
            await _accountRepo.SaveAsync(ct);
        }
        catch (Exception e)
        {
            var dbErrors = new[]
            {
                new ApiError("500", "Database error")
            };
            return ApiResponse<CustomerAccountSettingsResponseDto>.Fail(dbErrors);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CustomerAccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid customerId,
        CustomerPassUpdateRequestDto dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
            throw new UserAccountSettingNotFound();

        _accountRepo.SetOriginalRowVersion(settings, rowVersion, ct);
        var hash = _passwordService.Hash(dto.NewPassword);
        settings.PassHash = hash;

        try
        {
            await _accountRepo.SaveAsync(ct);
        }
        catch (Exception e)
        {
            var dbErrors = new[]
            {
                new ApiError("500", "Database error")
            };
            return ApiResponse<ApiGenericResponse>.Fail(dbErrors);
        }

        var responseDto = new ApiGenericResponse("200", "Operation successful");
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }

    private void ApplyProfileChanges(Customer account, JsonDocument dto)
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

    private void ApplySettingsChanges(CustomerAccountSettings settings, JsonDocument dto)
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

        if (root.TryGetProperty("canBeAddedToOrg", out var canProp))
        {
            if (canProp.ValueKind == JsonValueKind.Null)
                settings.CanBeAddedToOrganizations = false;
            else
                settings.CanBeAddedToOrganizations = canProp.GetBoolean();
        }
    }
}
