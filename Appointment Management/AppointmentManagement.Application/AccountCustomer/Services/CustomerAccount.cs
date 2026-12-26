using System.Text.Json;
using AppointmentManagement.Application.AccountCustomer.DTOs;
using AppointmentManagement.Application.AccountCustomer.Interfaces;
using AppointmentManagement.Application.AccountCustomer.ObjectFactory;
using AppointmentManagement.Application.Common.DTOs;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Application.Repository;

namespace AppointmentManagement.Application.AccountCustomer.Services;

public class CustomerAccount : ICustomerAccount
{
    private readonly ICustomerAccountRepository _accountRepo;
    private readonly IPasswordService _passwordService;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerAccount(ICustomerAccountRepository accountRepo, IPasswordService passwordService,
        IUnitOfWork unitOfWork)
    {
        _accountRepo = accountRepo;
        _passwordService = passwordService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ProfileResponseDto>> GetProfileAsync(Guid customerId, CancellationToken ct)
    {
        var account = await _accountRepo.GetProfileByIdAsync(customerId, ct);
        if (account == null)
        {
            var statusCode = ExceptionDescriptor.AccountNotFoundCode();
            var message = ExceptionDescriptor.AccountIdNotFoundMessage(customerId);
            var errors = new[]
            {
                new ApiError(statusCode, message)
            };
            return ApiResponse<ProfileResponseDto>.Fail(errors);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<ProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<AccountSettingsResponseDto>> GetAccountSettingsAsync(Guid customerId,
        CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.UserSettingNotFoundMessage(customerId);
            throw new UserAccountSettingNotFound(ExceptionCodes.CustomerSettingNotFound, message);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<AccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ProfileResponseDto>> UpdateProfileAsync(Guid customerId, JsonDocument dto,
        string rowVersion, CancellationToken ct)
    {
        var account = await _accountRepo.GetProfileByIdAsync(customerId, ct);
        if (account == null)
        {
            var statusCode = ExceptionDescriptor.AccountNotFoundCode();
            var message = ExceptionDescriptor.AccountIdNotFoundMessage(customerId);
            var errors = new[]
            {
                new ApiError(statusCode, message)
            };
            return ApiResponse<ProfileResponseDto>.Fail(errors);
        }

        var succeeded = false;
        try
        {
            _accountRepo.SetOriginalRowVersion(account, rowVersion, ct);
            var setter = new CustomerAccountChangeSetter();
            setter.ApplyProfileChanges(account, dto);
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _unitOfWork.ReloadEntityAsync(account, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(account);
        return ApiResponse<ProfileResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<AccountSettingsResponseDto>> UpdateAccountSettingsAsync(Guid customerId,
        JsonDocument dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.UserSettingNotFoundMessage(customerId);
            throw new UserAccountSettingNotFound(ExceptionCodes.CustomerSettingNotFound, message);
        }

        var succeeded = false;
        try
        {
            _accountRepo.SetOriginalRowVersion(settings, rowVersion, ct);
            var setter = new CustomerAccountChangeSetter();
            setter.ApplySettingsChanges(settings, dto);
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _unitOfWork.ReloadEntityAsync(settings, ct);
        }

        var responseDto = DtoFactory.CreateDtoFromEntity(settings);
        return ApiResponse<AccountSettingsResponseDto>.Ok(responseDto);
    }

    public async Task<ApiResponse<ApiGenericResponse>> UpdatePasswordAsync(Guid customerId,
        PasswordUpdateRequestDto dto, string rowVersion, CancellationToken ct)
    {
        var settings = await _accountRepo.GetSettingsAsync(customerId, ct);
        if (settings == null)
        {
            var message = ExceptionDescriptor.UserSettingNotFoundMessage(customerId);
            throw new UserAccountSettingNotFound(ExceptionCodes.CustomerSettingNotFound, message);
        }

        var succeeded = false;
        try
        {
            _accountRepo.SetOriginalRowVersion(settings, rowVersion, ct);
            var hash = _passwordService.Hash(dto.NewPassword);
            settings.PassHash = hash;
            await using var transaction = await _unitOfWork.BeginTransactionAsync(ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            succeeded = true;
        }
        finally
        {
            if (!succeeded)
                await _unitOfWork.ReloadEntityAsync(settings, ct);
        }

        var statusCode = ExceptionDescriptor.GenericOkStatusCode();
        var m = ExceptionDescriptor.GenericOkMessage();
        var responseDto = new ApiGenericResponse(statusCode, m);
        return ApiResponse<ApiGenericResponse>.Ok(responseDto);
    }
}
