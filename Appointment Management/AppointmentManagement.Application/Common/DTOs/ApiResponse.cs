namespace AppointmentManagement.Application.Common.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; private set; }
    public T? Data { get; private set; }
    public ApiError[]? Errors { get; private set; } = [];

    public static ApiResponse<T> Ok(T? data)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
        };
    }

    public static ApiResponse<T> Fail(ApiError[]? errors)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Errors = errors,
        };
    }
}
