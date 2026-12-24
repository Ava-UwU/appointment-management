using AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;
using AppointmentManagement.Application.Auth.OrganizationStaff.Interfaces;
using AppointmentManagement.Application.Auth.OrganizationStaff.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;

namespace AppointmentManagement.Application.Auth.OrganizationStaff.Services;

public class OrgStaffAuth : IOrgStaffAuth
{
    private readonly IOrgStaffAccountRepository _accountRepo;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;

    public OrgStaffAuth(IOrgStaffAccountRepository accountRepo, ITokenService tokenService,
        IPasswordService passwordService)
    {
        _accountRepo = accountRepo;
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    public async Task<ApiResponse<OrgStaffLoginResponseDto>> LoginAsync(OrgStaffLoginRequestDto dto,
        CancellationToken ct)
    {
        var account = await GetProfileByEmailAsync(dto.Email, ct);
        if (account == null)
        {
            var nullErrors = new[]
            {
                new ApiError("401", "No account found with the provided email")
            };
            return ApiResponse<OrgStaffLoginResponseDto>.Fail(nullErrors);
        }

        var settings = await _accountRepo.GetSettingsAsync(account.Id, ct);
        if (settings == null)
            throw new UserAccountSettingNotFound();

        var validPass = _passwordService.VerifyHash(dto.Password, settings.PassHash);
        if (validPass)
        {
            var accessToken = _tokenService.GetJwtToken();
            var refreshToken = _tokenService.GetJwtToken();
            var responseDto = new OrgStaffLoginResponseDto(accessToken, refreshToken);
            return ApiResponse<OrgStaffLoginResponseDto>.Ok(responseDto);
        }

        var passErrors = new[]
        {
            new ApiError("401", "Invalid password")
        };
        return ApiResponse<OrgStaffLoginResponseDto>.Fail(passErrors);
    }

    public async Task<ApiResponse<OrgStaffRegisterResponseDto>> RegisterAsync(OrgStaffRegisterRequestDto dto,
        CancellationToken ct)
    {
        var existingAccount = await GetProfileByEmailAsync(dto.Email, ct);
        if (existingAccount != null)
        {
            var existingErrors = new[]
            {
                new ApiError("401", "Account with provided email already exists")
            };
            return ApiResponse<OrgStaffRegisterResponseDto>.Fail(existingErrors);
        }

        var profileEntity = EntityFactory.CreateProfileFromDto(dto);
        var settingsEntity = EntityFactory.CreateSettingsFromDto(profileEntity.Id, dto, _passwordService);

        try
        {
            await _accountRepo.AddProfileAsync(profileEntity, ct);
            await _accountRepo.AddSettingsAsync(settingsEntity, ct);
            await _accountRepo.SaveAsync(ct);
        }
        catch (Exception e)
        {
            var dbErrors = new[]
            {
                new ApiError("500", "Database error")
            };
            return ApiResponse<OrgStaffRegisterResponseDto>.Fail(dbErrors);
        }

        var accessToken = _tokenService.GetJwtToken();
        var refreshToken = _tokenService.GetJwtToken();
        var responseDto = new OrgStaffRegisterResponseDto(accessToken, refreshToken);
        return ApiResponse<OrgStaffRegisterResponseDto>.Ok(responseDto);
    }

    private async Task<Domain.Entities.Users.OrganizationStaff?> GetProfileByEmailAsync(string email,
        CancellationToken ct)
    {
        var e = email.Trim().ToLowerInvariant();
        var account = await _accountRepo.GetProfileByEmailAsync(e, ct);
        return account;
    }
}
