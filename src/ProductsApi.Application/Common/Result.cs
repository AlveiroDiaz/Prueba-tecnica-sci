namespace ProductsApi.Application.Common;

/// <summary>
/// Represents the outcome of an application operation without relying on
/// exceptions for expected flows (not found, validation errors, etc.).
/// Controllers translate this into the appropriate HTTP response.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ErrorType ErrorType { get; }
    public string? ErrorMessage { get; }
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }

    private Result(
        bool isSuccess,
        T? value,
        ErrorType errorType,
        string? errorMessage,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorType = errorType;
        ErrorMessage = errorMessage;
        ValidationErrors = validationErrors;
    }

    public static Result<T> Success(T value) =>
        new(true, value, ErrorType.None, null);

    public static Result<T> NotFound(string message) =>
        new(false, default, ErrorType.NotFound, message);

    public static Result<T> ValidationFailed(IReadOnlyDictionary<string, string[]> errors) =>
        new(false, default, ErrorType.Validation, "Validation failed.", errors);

    public static Result<T> ExternalError(string message) =>
        new(false, default, ErrorType.ExternalServiceError, message);

    public static Result<T> Failure(string message) =>
        new(false, default, ErrorType.Unexpected, message);
}
