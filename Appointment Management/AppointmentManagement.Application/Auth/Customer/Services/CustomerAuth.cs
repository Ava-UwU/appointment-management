using AppointmentManagement.Application.Auth.Customer.DTOs;
using AppointmentManagement.Application.Auth.Customer.Interfaces;
using AppointmentManagement.Application.Common.DTOs;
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
        var email = dto.Email.Trim().ToLowerInvariant();
        var account = await _accountRepo.GetByEmail(email, ct);
        ApiResponse<CustomerLoginResponseDto> res;
        if (account == null)
        {
            var nullErrors = new[]
            {
                new ApiError("401", "No account found with the provided email")
            };
            res = ApiResponse<CustomerLoginResponseDto>.Fail(nullErrors);
            return res;
        }

        var validPass = _passwordService.VerifyHash(dto.Password, account.PassHash);
        if (validPass)
        {
            var accessToken = _tokenService.GetJwtToken();
            var refreshToken = _tokenService.GetJwtToken();
            var responseDto = new CustomerLoginResponseDto(accessToken, refreshToken);
            res = ApiResponse<CustomerLoginResponseDto>.Ok(responseDto);
            return res;
        }

        var passErrors = new[]
        {
            new ApiError("401", "Invalid password")
        };
        res = ApiResponse<CustomerLoginResponseDto>.Fail(passErrors);
        return res;
    }

    public async Task<ApiResponse<CustomerRegisterResponseDto>> RegisterAsync(CustomerRegisterRequestDto dto,
        CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var existingAccount = await _accountRepo.GetByEmail(email, ct);
        ApiResponse<CustomerRegisterResponseDto> res;
        if (existingAccount != null)
        {
            var existingErrors = new[]
            {
                new ApiError("401", "Account with provided email already exists")
            };
            res = ApiResponse<CustomerRegisterResponseDto>.Fail(existingErrors);
            return res;
        }

        var entity = new Domain.Entities.Users.Customer()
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
            res = ApiResponse<CustomerRegisterResponseDto>.Fail(dbErrors);
            return res;
        }

        var accessToken = _tokenService.GetJwtToken();
        var refreshToken = _tokenService.GetJwtToken();
        var responseDto = new CustomerRegisterResponseDto(accessToken, refreshToken);
        res = ApiResponse<CustomerRegisterResponseDto>.Ok(responseDto);
        return res;
    }
}
