namespace FoundBureau.Api.Models;

public sealed record ServiceResult<T>(T? Value, int? ErrorStatus, string? ErrorMessage)
{
    public bool IsSuccess => ErrorStatus is null;

    public static ServiceResult<T> Success(T value) => new(value, null, null);
    public static ServiceResult<T> Failure(int status, string message) => new(default, status, message);
}
