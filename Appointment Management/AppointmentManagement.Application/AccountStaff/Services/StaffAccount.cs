using System.Text.Json;
using AppointmentManagement.Application.AccountStaff.DTOs;
using AppointmentManagement.Application.AccountStaff.Helpers;
using AppointmentManagement.Application.AccountStaff.Interfaces;
using AppointmentManagement.Application.AccountStaff.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Settings;
using AppointmentManagement.Domain.Entities.Users;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using EntityFactory = AppointmentManagement.Application.Auth.Staff.ObjectFactory.EntityFactory;

namespace AppointmentManagement.Application.AccountStaff.Services;

public class StaffAccount : IStaffAccount
{
    private readonly IStaffAccountRepository _accountRepo;
    private readonly ICompanyRepository _companyRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<StaffAccount> _logger;

    public StaffAccount(IStaffAccountRepository accountRepo, ICompanyRepository companyRepo, IRoleRepository roleRepo,
        IPasswordService passwordService, ILogger<StaffAccount> logger)
    {
        _accountRepo = accountRepo;
        _companyRepo = companyRepo;
        _roleRepo = roleRepo;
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

    public async Task<ApiResponse<CompanyProfileResponseDto>> GetCompanyProfileAsync(Guid companyId,
        CancellationToken ct)
    {
        var company = await _companyRepo.GetCompanyProfileWithStaffCountAsync(companyId, ct);
        if (!company.HasValue)
        {
            var message = ResponseDescriptor.CompanyWithIdNotFound(companyId);
            throw new CompanyIdNotFound(ResponseAppCodes.CompanyIdNotFound, message);
        }

        var val = company.Value;
        var responseDto = DtoFactory.CreateDtoFromEntity(val.Item1, val.Item2);
        return ApiResponse<CompanyProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid staffId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _companyRepo.GetStaffCompanySettingsAsync(staffId, companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.StaffCompanySettingsNotFoundMessage(staffId, companyId);
            throw new StaffCompanySettingsNotFound(ResponseAppCodes.StaffCompanySettingsNotFound, message);
        }

        var response = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CompanySettingsResponseDto>.Ok(response);
    }

    public async Task<ApiResponse<CompanyProfileResponseDto[]>> GetCompaniesAsync(Guid staffId, CancellationToken ct)
    {
        var companies = await _companyRepo.GetStaffCompaniesAsync(staffId, ct);
        if (companies == null || companies.Length == 0)
            return ApiResponse<CompanyProfileResponseDto[]>.Ok([]);

        var dtos = companies.Select(DtoFactory.CreateDtoFromEntity).ToArray();
        return ApiResponse<CompanyProfileResponseDto[]>.Ok(dtos);
    }

    public async Task<ApiResponse<ApiGenericResponse>> LeaveCompany(Guid staffId, Guid companyId, CancellationToken ct)
    {
        var role = await _roleRepo.GetRoleAsync(staffId, companyId, ct);
        if (role == null)
        {
            var message = ResponseDescriptor.StaffCompanyRoleNotFound(staffId, companyId);
            throw new StaffCompanyRoleNotFound(ResponseAppCodes.StaffCompanyRoleNotFound, message);
        }

        if (role.Role == CompanyRole.Staff)
        {
            await _roleRepo.DeleteRoleAsync(role, ct);
            await _accountRepo.SaveAsync(ct);
            var response = new ApiGenericResponse(ResponseHttpCodes.GenericOkHttpCode(),
                ResponseDescriptor.GenericOkMessage());
            return ApiResponse<ApiGenericResponse>.Ok(response);
        }

        var errors = new[]
        {
            new ApiError(ResponseHttpCodes.UnauthorizedHttpCode(),
                ResponseDescriptor.CompanyRoleNotAuthorizedForAction(role.Role))
        };
        return ApiResponse<ApiGenericResponse>.Fail(errors);
    }

    public async Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid staffId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        var account = await GetProfileEntityAsync(staffId, ct);
        var succeeded = false;
        try
        {
            await _accountRepo.SetOriginalRowVersionAsync(account, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
            setter.ApplyProfileChanges(account, dto);
            await _accountRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _accountRepo.ReloadEntityAsync(account, ct);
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
            await _accountRepo.SetOriginalRowVersionAsync(settings, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
            setter.ApplySettingsChanges(settings, dto);
            await _accountRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _accountRepo.ReloadEntityAsync(settings, ct);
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
            await _accountRepo.SetOriginalRowVersionAsync(settings, rowVersion, ct);
            var setter = new StaffAccountChangeSetter();
            setter.ApplySettingsChanges(settings, dto);
            await _accountRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _accountRepo.ReloadEntityAsync(settings, ct);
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
            await _accountRepo.SetOriginalRowVersionAsync(settings, rowVersion, ct);
            var hash = _passwordService.Hash(dto.NewPassword);
            settings.PassHash = hash;
            await _accountRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _accountRepo.ReloadEntityAsync(settings, ct);
        }

        var statusCode = ResponseHttpCodes.GenericOkHttpCode();
        var m = ResponseDescriptor.GenericOkMessage();
        var responseDto = new ApiGenericResponse(statusCode, m);
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }

    private async Task<Staff> GetProfileEntityAsync(Guid staffId, CancellationToken ct)
    {
        var profile = await _accountRepo.GetProfileByIdAsync(staffId, ct);
        if (profile == null)
        {
            var message = ResponseDescriptor.AccountIdNotFoundMessage(staffId);
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound, message);
        }

        return profile;
    }

    private async Task<StaffAccountSettings> GetAccountSettingsEntityAsync(Guid staffId, CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(staffId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.UserSettingNotFoundMessage(staffId);
            var ex = new UserAccountSettingNotFound(ResponseAppCodes.CustomerSettingNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultSettings(staffId);
            await _accountRepo.AddSettingsAsync(settings, ct);
        }

        return settings;
    }

    private async Task<StaffCompanySettings> GetCompanySettingsEntityAsync(Guid staffId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _companyRepo.GetStaffCompanySettingsAsync(staffId, companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.StaffCompanySettingsNotFoundMessage(staffId, companyId);
            var ex = new StaffCompanySettingsNotFound(ResponseAppCodes.StaffCompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultStaffCompanySettings(staffId, companyId);
            await _companyRepo.AddStaffCompanySettingsAsync(settings, ct);
        }

        return settings;
    }
}
