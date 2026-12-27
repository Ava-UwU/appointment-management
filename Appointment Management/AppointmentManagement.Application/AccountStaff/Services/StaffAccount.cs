using System.Text.Json;
using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AccountStaff.Helpers;
using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.AccountStaff.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Exceptions.Descriptors;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository.Repositories;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;
using Microsoft.Extensions.Logging;
using EntityFactory = AppointmentManagement.Application.Auth.Staff.ObjectFactory.EntityFactory;

namespace AppointmentManagement.Application.AccountStaff.Services;

public class StaffAccount : IStaffAccount
{
    private readonly IStaffAccountRepository _repo;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<StaffAccount> _logger;

    public StaffAccount(IStaffAccountRepository repo, IPasswordService passwordService, ILogger<StaffAccount> logger)
    {
        _repo = repo;
        _passwordService = passwordService;
        _logger = logger;
    }

    public async Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid staffId, CancellationToken ct)
    {
        var account = await GetProfileEntityAsync(staffId, ct);
        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<ProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<AccountSettingsResponseDto>> GetAccountSettingsAsync(Guid staffId,
        CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(staffId, ct);
        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<AccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid staffId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _repo.GetCompanySettingsAsync(staffId, companyId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.StaffCompanySettingsNotFoundMessage(staffId, companyId);
            throw new StaffCompanySettingsNotFound(ExceptionCodes.StaffCompanySettingsNotFound, message);
        }

        var response = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CompanySettingsResponseDto>.Ok(response);
    }

    public async Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid staffId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        var account = await GetProfileEntityAsync(staffId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(account, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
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

    public async Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid staffId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(staffId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(settings, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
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

    public async Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid staffId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await GetCompanySettingsEntityAsync(staffId, companyId, ct);
        var succeeded = false;
        try
        {
            _repo.SetOriginalRowVersion(settings, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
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
        return ApiResponse<CompanySettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid staffId, PasswordUpdateRequestDto dto,
        string rowVersion, CancellationToken ct)
    {
        var settings = await GetAccountSettingsEntityAsync(staffId, ct);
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

    private async Task<Staff> GetProfileEntityAsync(Guid staffId, CancellationToken ct)
    {
        var profile = await _repo.GetProfileByIdAsync(staffId, ct);
        if (profile == null)
        {
            var message = ExceptionDescriptor.AccountIdNotFoundMessage(staffId);
            throw new UserAccountNotFound(ExceptionCodes.AccountIdNotFound, message);
        }

        return profile;
    }

    private async Task<StaffAccountSettings> GetAccountSettingsEntityAsync(Guid staffId, CancellationToken ct)
    {
        var settings = await _repo.GetSettingsAsync(staffId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.UserSettingNotFoundMessage(staffId);
            var ex = new UserAccountSettingNotFound(ExceptionCodes.CustomerSettingNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultSettings(staffId);
            await _repo.AddSettingsAsync(settings, ct);
        }

        return settings;
    }

    private async Task<StaffCompanySettings> GetCompanySettingsEntityAsync(Guid staffId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _repo.GetCompanySettingsAsync(staffId, companyId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.StaffCompanySettingsNotFoundMessage(staffId, companyId);
            var ex = new StaffCompanySettingsNotFound(ExceptionCodes.StaffCompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultStaffCompanySettings(staffId, companyId);
            await _repo.AddCompanySettingsAsync(settings, ct);
        }

        return settings;
    }
}
