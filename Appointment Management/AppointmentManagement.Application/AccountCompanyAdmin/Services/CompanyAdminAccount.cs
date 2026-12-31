using System.Text.Json;
using AppointmentManagement.Application.AccountCompanyAdmin.DTOs;
using AppointmentManagement.Application.AccountCompanyAdmin.Helpers;
using AppointmentManagement.Application.AccountCompanyAdmin.Interfaces;
using AppointmentManagement.Application.AccountStaff.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;
using AppointmentManagement.Domain.Entities.Companies;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using EntityFactory = AppointmentManagement.Application.AccountCompanyAdmin.ObjectFactory.EntityFactory;

namespace AppointmentManagement.Application.AccountCompanyAdmin.Services;

public class CompanyAdminAccount : ICompanyAdminAccount
{
    private record CompanyAuthorizeResult
    {
        public CompanyAuthorizeResult(bool success, StaffRole? role, ApiError[]? errors)
        {
            Success = success;
            Role = role;
            Errors = errors;
        }

        public bool Success { get; init; }
        public StaffRole? Role { get; init; }
        public ApiError[]? Errors { get; init; }
    }

    private readonly ICompanyRepository _companyRepo;
    private readonly IStaffAccountRepository _accountRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CompanyAdminAccount> _logger;

    public CompanyAdminAccount(ICompanyRepository companyRepo, IStaffAccountRepository accountRepo,
        IRoleRepository roleRepo, IUnitOfWork unitOfWork, ILogger<CompanyAdminAccount> logger)
    {
        _companyRepo = companyRepo;
        _accountRepo = accountRepo;
        _roleRepo = roleRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid adminId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _companyRepo.GetCompanySettingsAsync(companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.CompanySettingsNotFoundMessage(companyId);
            var ex = new CompanySettingsNotFound(ResponseAppCodes.CompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultCompanySettingsEntity(companyId);
            await _companyRepo.AddCompanySettingsAsync(settings, ct);
        }

        var responseDto = ObjectFactory.DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CompanySettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<StaffProfileResponseDto[]>> GetStaffProfileAsync(Guid adminId, Guid companyId,
        CancellationToken ct)
    {
        var data = await GetStaffProfilesAsync(companyId, ct);
        return ApiResponse<StaffProfileResponseDto[]>.Ok(data);
    }

    public async Task<ApiResponse<CompanyProfileResponseDto>> CreateNewCompany(Guid adminId,
        CreateCompanyRequestDto dto, CancellationToken ct)
    {
        var company = EntityFactory.CreateCompanyEntityFromDto(dto);
        var settings = EntityFactory.CreateDefaultCompanySettingsEntity(company.Id);
        var role = EntityFactory.CreateRoleEntity(adminId, company.Id, CompanyRole.Admin);

        var transaction = await _unitOfWork.BeginTransactionAsync(ct);
        await _companyRepo.AddCompanyAsync(company, ct);
        await _companyRepo.AddCompanySettingsAsync(settings, ct);
        await _roleRepo.AddRoleAsync(role, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var responseDto = DtoFactory.CreateDtoFromEntity(company, 1);
        return ApiResponse<CompanyProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> DeleteCompany(Guid adminId, Guid companyId, CancellationToken ct)
    {
        var company = await GetCompanyEntityAsync(companyId, ct);
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<ApiGenericResponse>.Fail(authResult.Errors);

        var transaction = await _unitOfWork.BeginTransactionAsync(ct);
        await _companyRepo.DeleteCompanyAsync(company, ct);
        await _companyRepo.DeleteCompanySettingsAsync(companyId, ct);
        await _roleRepo.DeleteAllRolesAsync(company, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var responseDto = new ApiGenericResponse(ResponseHttpCodes.GenericOkHttpCode(),
            ResponseDescriptor.GenericOkMessage());
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanyProfileResponseDto>> UpdateCompanyProfileAsync(Guid adminId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var company = await GetCompanyEntityWithStaffCountAsync(companyId, ct);
        if (!company.HasValue)
        {
            throw new CompanyIdNotFound(ResponseAppCodes.CompanyIdNotFound,
                ResponseDescriptor.CompanyWithIdNotFound(companyId));
        }

        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<CompanyProfileResponseDto>.Fail(authResult.Errors);

        await _companyRepo.SetOriginalRowVersionAsync(company.Value.Item1, rowVersion, ct);
        var setter = new CompanyChangeSetter();
        setter.ApplyChanges(company.Value.Item1, dto);
        var succeeded = false;
        try
        {
            await _companyRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _companyRepo.ReloadEntityAsync(company.Value.Item1, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(company.Value.Item1, company.Value.Item2);
        return ApiResponse<CompanyProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid adminId,
        Guid companyId, JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _companyRepo.GetCompanySettingsAsync(companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.CompanySettingsNotFoundMessage(companyId);
            var ex = new CompanySettingsNotFound(ResponseAppCodes.CompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultCompanySettingsEntity(companyId);
            await _companyRepo.AddCompanySettingsAsync(settings, ct);
        }

        await _companyRepo.SetOriginalRowVersionAsync(settings, rowVersion, ct);
        var setter = new CompanyChangeSetter();
        setter.ApplyChanges(settings, dto);
        var succeeded = false;
        try
        {
            await _companyRepo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _companyRepo.ReloadEntityAsync(settings, ct);
        }

        var responseDto = ObjectFactory.DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<CompanySettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<StaffProfileResponseDto[]>> AddStaffAsync(Guid adminId, Guid companyId, Guid staffId,
        CancellationToken ct)
    {
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<StaffProfileResponseDto[]>.Fail(authResult.Errors);

        var staffExists = await _accountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }

        var isMember = await _roleRepo.RoleExists(staffId, companyId, ct);
        if (!isMember)
        {
            var role = EntityFactory.CreateRoleEntity(staffId, companyId, CompanyRole.Staff);
            var staffCompanySettings =
                Auth.Staff.ObjectFactory.EntityFactory.CreateDefaultStaffCompanySettings(staffId, companyId);
            var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _roleRepo.AddRoleAsync(role, ct);
            await _companyRepo.AddStaffCompanySettingsAsync(staffCompanySettings, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        var data = await GetStaffProfilesAsync(companyId, ct);
        return ApiResponse<StaffProfileResponseDto[]>.Ok(data);
    }

    public async Task<ApiResponse<StaffProfileResponseDto[]>> RemoveStaffAsync(Guid adminId, Guid companyId,
        Guid staffId, CancellationToken ct)
    {
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<StaffProfileResponseDto[]>.Fail(authResult.Errors);

        var staffExists = await _accountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }

        var isMember = await _roleRepo.RoleExists(staffId, companyId, ct);
        if (isMember)
        {
            var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _roleRepo.DeleteRoleAsync(staffId, companyId, ct);
            await _companyRepo.DeleteStaffCompanySettingsAsync(staffId, companyId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        var data = await GetStaffProfilesAsync(companyId, ct);
        return ApiResponse<StaffProfileResponseDto[]>.Ok(data);
    }

    public async Task<ApiResponse<StaffProfileResponseDto[]>> SetStaffRoleAsync(Guid adminId, Guid companyId,
        Guid staffId, CompanyRole newRole, string rowVersion, CancellationToken ct)
    {
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<StaffProfileResponseDto[]>.Fail(authResult.Errors);

        var staffExists = await _accountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }

        var role = await _roleRepo.GetRoleAsync(staffId, companyId, ct);
        if (role == null)
        {
            var errors = new[]
            {
                new ApiError(ResponseHttpCodes.ResourceNotFoundHttpCode(),
                    ResponseDescriptor.StaffCompanyRoleNotFound(staffId, companyId))
            };
            return ApiResponse<StaffProfileResponseDto[]>.Fail(errors);
        }

        if (role.Role != newRole)
        {
            await _companyRepo.SetOriginalRowVersionAsync(role, rowVersion, ct);
            role.Role = newRole;
            var succeeded = false;
            try
            {
                await _companyRepo.SaveAsync(ct);
                succeeded = true;
            }
            finally
            {
                if (!succeeded)
                    await _companyRepo.ReloadEntityAsync(role, ct);
            }
        }

        var data = await GetStaffProfilesAsync(companyId, ct);
        return ApiResponse<StaffProfileResponseDto[]>.Ok(data);
    }

    private async Task<StaffProfileResponseDto[]> GetStaffProfilesAsync(Guid companyId, CancellationToken ct)
    {
        var staff = await _roleRepo.GetCompanyStaffRoleAsync(companyId, ct);
        return staff == null
            ? []
            : staff.Select(a => ObjectFactory.DtoFactory.CreateDtoFromEntity(a.Staff, a.Role)).ToArray();
    }

    private async Task<Company> GetCompanyEntityAsync(Guid companyId, CancellationToken ct)
    {
        var company = await _companyRepo.GetCompanyProfileAsync(companyId, ct);
        if (company == null)
        {
            throw new CompanyIdNotFound(ResponseAppCodes.CompanyIdNotFound,
                ResponseDescriptor.CompanyWithIdNotFound(companyId));
        }

        return company;
    }

    private async Task<(Company, int)?> GetCompanyEntityWithStaffCountAsync(Guid companyId, CancellationToken ct)
    {
        var company = await _companyRepo.GetCompanyProfileWithStaffCountAsync(companyId, ct);
        if (!company.HasValue)
        {
            throw new CompanyIdNotFound(ResponseAppCodes.CompanyIdNotFound,
                ResponseDescriptor.CompanyWithIdNotFound(companyId));
        }

        return company.Value;
    }

    private async Task<CompanyAuthorizeResult> Authorize(Guid adminId, Guid companyId, CompanyRole targetRole,
        CancellationToken ct)
    {
        var role = await _roleRepo.GetRoleAsync(adminId, companyId, ct);
        if (role == null)
        {
            throw new StaffCompanyRoleNotFound(ResponseAppCodes.StaffCompanyRoleNotFound,
                ResponseDescriptor.StaffCompanyRoleNotFound(adminId, companyId));
        }

        if (role.Role == targetRole)
            return new CompanyAuthorizeResult(true, role, null);

        var errors = new[]
        {
            new ApiError(ResponseHttpCodes.UnauthorizedHttpCode(),
                ResponseDescriptor.CompanyRoleNotAuthorizedForAction(role.Role))
        };
        return new CompanyAuthorizeResult(false, null, errors);
    }
}
