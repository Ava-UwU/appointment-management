using System.Text.Json;
using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Application.AccountCustomer.Helpers;
using AppointmentManagement.Application.AccountCustomer.Interfaces;
using AppointmentManagement.Application.AccountCustomer.ObjectFactory;
using AppointmentManagement.Application.Auth.Customer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Exceptions.Descriptors;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Application.Repository.Repositories;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;
using Microsoft.Extensions.Logging;

namespace AppointmentManagement.Application.AccountCustomer.Services;

public class CustomerAccount : ICustomerAccount
{
    private readonly ICustomerAccountRepository _repo;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<CustomerAccount> _logger;

    public CustomerAccount(ICustomerAccountRepository repo, IPasswordService passwordService,
        ILogger<CustomerAccount> logger)
    {
        _repo = repo;
        _passwordService = passwordService;
        _logger = logger;
    }

    public async Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid customerId, CancellationToken ct)
    {
        var account = await GetProfileEntityAsync(customerId, ct);
        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<ProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<AccountSettingsResponseDto>> GetAccountSettingsAsync(Guid customerId,
        CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(customerId, ct);
        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<AccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        var account = await GetProfileEntityAsync(customerId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(account, rowVersion, ct);
            var setter = new CustomerAccountChangeSetter();
            setter.ApplyProfileChanges(account, dto);
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(account, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<ProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid customerId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(customerId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(settings, rowVersion, ct);
            var setter = new CustomerAccountChangeSetter();
            setter.ApplySettingsChanges(settings, dto);
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(settings, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<AccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid customerId,
        PasswordUpdateRequestDto dto, string rowVersion, CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(customerId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(settings, rowVersion, ct);
            var hash = _passwordService.Hash(dto.NewPassword);
            settings.PassHash = hash;
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(settings, ct);
        }

        var statusCode = ExceptionDescriptor.GenericOkStatusCode();
        var m = ExceptionDescriptor.GenericOkMessage();
        var responseDto = new ApiGenericResponse(statusCode, m);
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }

    private async Task<Customer> GetProfileEntityAsync(Guid customerId, CancellationToken ct)
    {
        var profile = await _repo.GetProfileByIdAsync(customerId, ct);
        if (profile == null)
        {
            var message = ExceptionDescriptor.AccountIdNotFoundMessage(customerId);
            throw new UserAccountNotFound(ExceptionCodes.AccountIdNotFound, message);
        }

        return profile;
    }

    private async Task<CustomerAccountSettings> GetAccountSettingsEntityAsync(Guid customerId, CancellationToken ct)
    {
        var settings = await _repo.GetSettingsAsync(customerId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.UserSettingNotFoundMessage(customerId);
            var ex = new UserAccountSettingNotFound(ExceptionCodes.CustomerSettingNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultSettings(customerId);
            await _repo.AddSettingsAsync(settings, ct);
        }

        return settings;
    }
}
