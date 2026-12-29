using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Auth.Customer.Interfaces;
using AppointmentManagement.Application.Auth.Customer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Common.ResponseDescriptors;
using AppointmentManagement.Application.Repository;

namespace AppointmentManagement.Application.Auth.Customer.Services;

public class CustomerAuth : ICustomerAuth
{
    private readonly ICustomerAccountRepository _accountRepo;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerAuth(ICustomerAccountRepository accountRepo, ITokenService tokenService,
        IPasswordService passwordService, IUnitOfWork unitOfWork)
    {
        _accountRepo = accountRepo;
        _tokenService = tokenService;
        _passwordService = passwordService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto dto,
        CancellationToken ct)
    {
        var account = await GetProfileByEmailAsync(dto.Email, ct);
        if (account == null)
        {
            var statusCode = ResponseHttpCodes.ResourceNotFoundHttpCode();
            var message = ResponseDescriptor.AccountEmailNotFoundMessage(dto.Email);
            var nullErrors = new[]
            {
                new ApiError(statusCode, message)
            };
            return ApiResponse<LoginResponseDto>.Fail(nullErrors);
        }

        var settings = await _accountRepo.GetSettingsAsync(account.Id, ct);
        if (settings == null)
        {
            var message = ResponseDescriptor.UserSettingNotFoundMessage(account.Id);
            throw new UserAccountSettingNotFound(ResponseAppCodes.CustomerSettingNotFound, message);
        }

        var validPass = _passwordService.VerifyHash(dto.Password, settings.PassHash);
        if (validPass)
        {
            var accessToken = _tokenService.GetJwtToken();
            var refreshToken = _tokenService.GetJwtToken();
            var responseDto = new LoginResponseDto(accessToken, refreshToken);
            return ApiResponse<LoginResponseDto>.Ok(responseDto);
        }

        var ipStatusCode = ResponseHttpCodes.InvalidPasswordHttpCode();
        var ipMessage = ResponseDescriptor.InvalidPasswordMessage();
        var passErrors = new[]
        {
            new ApiError(ipStatusCode, ipMessage)
        };
        return ApiResponse<LoginResponseDto>.Fail(passErrors);
    }

    public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto dto,
        CancellationToken ct)
    {
        var existingAccount = await GetProfileByEmailAsync(dto.Email, ct);
        if (existingAccount != null)
        {
            var statusCode = ResponseHttpCodes.ResourceAlreadyExistsHttpCode();
            var message = ResponseDescriptor.AccountAlreadyExistsMessage();
            var existingErrors = new[]
            {
                new ApiError(statusCode, message)
            };
            return ApiResponse<RegisterResponseDto>.Fail(existingErrors);
        }

        var profileEntity = EntityFactory.CreateProfileFromDto(dto);
        var settingsEntity = EntityFactory.CreateSettingsFromDto(profileEntity.Id, dto, _passwordService);

        await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
        await _accountRepo.AddProfileAsync(profileEntity, ct);
        await _accountRepo.AddSettingsAsync(settingsEntity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var accessToken = _tokenService.GetJwtToken();
        var refreshToken = _tokenService.GetJwtToken();
        var responseDto = new RegisterResponseDto(accessToken, refreshToken);
        return ApiResponse<RegisterResponseDto>.Ok(responseDto);
    }

    private async Task<Domain.Entities.Users.Customer?> GetProfileByEmailAsync(string email, CancellationToken ct)
    {
        var e = email.Trim().ToLowerInvariant();
        var account = await _accountRepo.GetProfileByEmailAsync(e, ct);
        return account;
    }
}
