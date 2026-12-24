using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Auth.Customer.Interfaces;
using AppointmentManagement.Application.Auth.Customer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;

namespace AppointmentManagement.Application.Auth.Customer.Services;

public class CustomerAuth : ICustomerAuth
{
    private readonly ICustomerAccountRepository _accountRepo;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;

    public CustomerAuth(ICustomerAccountRepository accountRepo, ITokenService tokenService,
        IPasswordService passwordService)
    {
        _accountRepo = accountRepo;
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    public async Task<ApiResponse<CustomerLoginResponseDto>> LoginAsync(CustomerLoginRequestDto dto,
        CancellationToken ct)
    {
        var account = await GetProfileByEmailAsync(dto.Email, ct);
        if (account == null)
        {
            var nullErrors = new[]
            {
                new ApiError("401", "No account found with the provided email")
            };
            return ApiResponse<CustomerLoginResponseDto>.Fail(nullErrors);
        }

        var settings = await _accountRepo.GetSettingsAsync(account.Id, ct);
        if (settings == null)
            throw new UserAccountSettingNotFound();

        var validPass = _passwordService.VerifyHash(dto.Password, settings.PassHash);
        if (validPass)
        {
            var accessToken = _tokenService.GetJwtToken();
            var refreshToken = _tokenService.GetJwtToken();
            var responseDto = new CustomerLoginResponseDto(accessToken, refreshToken);
            return ApiResponse<CustomerLoginResponseDto>.Ok(responseDto);
        }

        var passErrors = new[]
        {
            new ApiError("401", "Invalid password")
        };
        return ApiResponse<CustomerLoginResponseDto>.Fail(passErrors);
    }

    public async Task<ApiResponse<CustomerRegisterResponseDto>> RegisterAsync(CustomerRegisterRequestDto dto,
        CancellationToken ct)
    {
        var existingAccount = await GetProfileByEmailAsync(dto.Email, ct);
        if (existingAccount != null)
        {
            var existingErrors = new[]
            {
                new ApiError("401", "Account with provided email already exists")
            };
            return ApiResponse<CustomerRegisterResponseDto>.Fail(existingErrors);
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
            return ApiResponse<CustomerRegisterResponseDto>.Fail(dbErrors);
        }

        var accessToken = _tokenService.GetJwtToken();
        var refreshToken = _tokenService.GetJwtToken();
        var responseDto = new CustomerRegisterResponseDto(accessToken, refreshToken);
        return ApiResponse<CustomerRegisterResponseDto>.Ok(responseDto);
    }

    private async Task<Domain.Entities.Users.Customer?> GetProfileByEmailAsync(string email, CancellationToken ct)
    {
        var e = email.Trim().ToLowerInvariant();
        var account = await _accountRepo.GetProfileByEmailAsync(e, ct);
        return account;
    }
}
