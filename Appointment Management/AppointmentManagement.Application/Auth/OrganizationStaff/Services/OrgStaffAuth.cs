using AppointmentManagement.Application.Auth.OrganizationStaff.DTOs;
using AppointmentManagement.Application.Auth.OrganizationStaff.Interfaces;
using AppointmentManagement.Application.Common.DTOs;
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
        var email = dto.Email.Trim().ToLowerInvariant();
        var account = await _accountRepo.GetByEmail(email, ct);
        ApiResponse<OrgStaffLoginResponseDto> res;
        if (account == null)
        {
            var nullErrors = new[]
            {
                new ApiError("401", "No account found with the provided email")
            };
            res = ApiResponse<OrgStaffLoginResponseDto>.Fail(nullErrors);
            return res;
        }

        var validPass = _passwordService.VerifyHash(dto.Password, account.PassHash);
        if (validPass)
        {
            var accessToken = _tokenService.GetJwtToken();
            var refreshToken = _tokenService.GetJwtToken();
            var responseDto = new OrgStaffLoginResponseDto(accessToken, refreshToken);
            res = ApiResponse<OrgStaffLoginResponseDto>.Ok(responseDto);
            return res;
        }

        var passErrors = new[]
        {
            new ApiError("401", "Invalid password")
        };
        res = ApiResponse<OrgStaffLoginResponseDto>.Fail(passErrors);
        return res;
    }

    public async Task<ApiResponse<OrgStaffRegisterResponseDto>> RegisterAsync(OrgStaffRegisterRequestDto dto,
        CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var existingAccount = await _accountRepo.GetByEmail(email, ct);
        ApiResponse<OrgStaffRegisterResponseDto> res;
        if (existingAccount != null)
        {
            var existingErrors = new[]
            {
                new ApiError("401", "Account with provided email already exists")
            };
            res = ApiResponse<OrgStaffRegisterResponseDto>.Fail(existingErrors);
            return res;
        }

        var entity = new Domain.Entities.Users.OrganizationStaff()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            PassHash = _passwordService.Hash(dto.Password),
            Phone = dto.Phone
        };
        
        try
        {
            await _accountRepo.AddAsync(entity, ct);
            await _accountRepo.SaveAsync(ct);
        }
        catch (Exception e)
        {
            var dbErrors = new[]
            {
                new ApiError("500", "Database error")
            };
            res = ApiResponse<OrgStaffRegisterResponseDto>.Fail(dbErrors);
            return res;
        }

        var accessToken = _tokenService.GetJwtToken();
        var refreshToken = _tokenService.GetJwtToken();
        var responseDto = new OrgStaffRegisterResponseDto(accessToken, refreshToken);
        res = ApiResponse<OrgStaffRegisterResponseDto>.Ok(responseDto);
        return res;
    }
}
