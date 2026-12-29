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
using AppointmentManagement.Application.Repository.Aggregates;
using AppointmentManagement.Domain.Entities.Company;
using AppointmentManagement.Domain.Entities.Users;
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

    private readonly ICompanyRepository _repo;
    private readonly IStaffAccountRepository _staffAccountRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CompanyAdminAccount> _logger;

    public CompanyAdminAccount(ICompanyRepository repo, IStaffAccountRepository staffAccountRepo,
        IUnitOfWork unitOfWork, ILogger<CompanyAdminAccount> logger)
    {
        _repo = repo;
        _staffAccountRepo = staffAccountRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> GetCompanySettingsAsync(Guid adminId, Guid companyId,
        CancellationToken ct)
    {
        var settings = await _repo.GetCompanySettingsAsync(companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.CompanySettingsNotFoundMessage(companyId);
            var ex = new CompanySettingsNotFound(ResponseAppCodes.CompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultCompanySettingsEntity(companyId);
            await _repo.AddCompanySettingsAsync(settings, ct);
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
        await _repo.AddCompanyAsync(company, ct);
        await _repo.AddCompanySettingsAsync(settings, ct);
        await _repo.AddCompanyRoleAsync(role, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var responseDto = DtoFactory.CreateDtoFromEntity(company);
        return ApiResponse<CompanyProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> DeleteCompany(Guid adminId, Guid companyId, CancellationToken ct)
    {
        var company = await GetCompanyEntityAsync(companyId, ct);
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<ApiGenericResponse>.Fail(authResult.Errors);

        var transaction = await _unitOfWork.BeginTransactionAsync(ct);
        await _repo.DeleteCompanyAsync(company, ct);
        await _repo.DeleteCompanySettingsAsync(companyId, ct);
        await _repo.DeleteCompanyRolesAsync(company, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var responseDto = new ApiGenericResponse(ResponseHttpCodes.GenericOkHttpCode(),
            ResponseDescriptor.GenericOkMessage());
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanyProfileResponseDto>> UpdateCompanyProfileAsync(Guid adminId, Guid companyId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var company = await GetCompanyEntityAsync(companyId, ct);
        var authResult = await Authorize(adminId, companyId, CompanyRole.Admin, ct);
        if (!authResult.Success)
            return ApiResponse<CompanyProfileResponseDto>.Fail(authResult.Errors);

        _repo.SetOriginalRowVersion(company, rowVersion, ct);
        var setter = new CompanyChangeSetter();
        setter.ApplyChanges(company, dto);
        var succeeded = false;
        try
        {
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(company, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(company);
        return ApiResponse<CompanyProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<CompanySettingsResponseDto>> UpdateCompanySettingsAsync(Guid adminId,
        Guid companyId, JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _repo.GetCompanySettingsAsync(companyId, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.CompanySettingsNotFoundMessage(companyId);
            var ex = new CompanySettingsNotFound(ResponseAppCodes.CompanySettingsNotFound, message);
            _logger.LogError(ex, ex.Message);

            settings = EntityFactory.CreateDefaultCompanySettingsEntity(companyId);
            await _repo.AddCompanySettingsAsync(settings, ct);
        }

        _repo.SetOriginalRowVersion(settings, rowVersion, ct);
        var setter = new CompanyChangeSetter();
        setter.ApplyChanges(settings, dto);
        var succeeded = false;
        try
        {
            await _repo.SaveAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _repo.ReloadEntityAsync(settings, ct);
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

        var staffExists = await _staffAccountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }
        
        var isMember = await _repo.RoleExists(staffId, companyId, ct);
        if (!isMember)
        {
            var role = EntityFactory.CreateRoleEntity(staffId, companyId, CompanyRole.Staff);
            var staffCompanySettings =
                Auth.Staff.ObjectFactory.EntityFactory.CreateDefaultStaffCompanySettings(staffId, companyId);
            var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _repo.AddCompanyRoleAsync(role, ct);
            await _staffAccountRepo.AddCompanySettingsAsync(staffCompanySettings, ct);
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

        var staffExists = await _staffAccountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }
        
        var isMember = await _repo.RoleExists(staffId, companyId, ct);
        if (isMember)
        {
            var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _repo.DeleteCompanyRoleAsync(staffId, companyId, ct);
            await _staffAccountRepo.DeleteStaffCompanySettingsAsync(staffId, companyId, ct);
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

        var staffExists = await _staffAccountRepo.StaffExistsAsync(staffId, ct);
        if (!staffExists)
        {
            throw new UserAccountIdNotFound(ResponseAppCodes.AccountIdNotFound,
                ResponseDescriptor.AccountIdNotFoundMessage(staffId));
        }

        var role = await _repo.GetCompanyRole(staffId, companyId, ct);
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
            _repo.SetOriginalRowVersion(role, rowVersion, ct);
            role.Role = newRole;
            var succeeded = false;
            try
            {
                await _repo.SaveAsync(ct);
                succeeded = true;
            }
            finally
            {
                if (!succeeded)
                    await _repo.ReloadEntityAsync(role, ct);
            }
        }

        var data = await GetStaffProfilesAsync(companyId, ct);
        return ApiResponse<StaffProfileResponseDto[]>.Ok(data);
    }

    private async Task<StaffProfileResponseDto[]> GetStaffProfilesAsync(Guid companyId, CancellationToken ct)
    {
        var staff = await _repo.GetCompanyStaffAsync(companyId, ct);
        return staff == null
            ? []
            : staff.Select(a => ObjectFactory.DtoFactory.CreateDtoFromEntity(a.Staff, a.Role)).ToArray();
    }

    private async Task<Company> GetCompanyEntityAsync(Guid companyId, CancellationToken ct)
    {
        var company = await _repo.GetCompanyAsync(companyId, ct);
        if (company == null)
        {
            throw new CompanyIdNotFound(ResponseAppCodes.CompanyIdNotFound,
                ResponseDescriptor.CompanyWithIdNotFound(companyId));
        }

        return company;
    }
    
    private async Task<CompanyAuthorizeResult> Authorize(Guid adminId, Guid companyId, CompanyRole targetRole,
        CancellationToken ct)
    {
        var role = await _repo.GetCompanyRole(adminId, companyId, ct);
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
