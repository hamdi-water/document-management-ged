
namespace GedBanque.Application.Abstractions.Integrations.Common;

public sealed record IntegrationError(
    string Code,
    string Message,
    int? HttpStatus = null,
    string? Details = null
);

public sealed class IntegrationResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public IntegrationError? Error { get; }

    private IntegrationResult(bool isSuccess, T? value, IntegrationError? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static IntegrationResult<T> Ok(T value) => new(true, value, null);

    public static IntegrationResult<T> Fail(string code, string message, int? httpStatus = null, string? details = null)
        => new(false, default, new IntegrationError(code, message, httpStatus, details));
}
