namespace EnglishLiveTutor.Application.Features.Identity;

public enum IdentityResultStatus
{
    Success,
    NotFound,
    Conflict,
    InvalidInput,
    Unauthorized
}

public sealed record IdentityResult<T>(
    IdentityResultStatus Status,
    T? Value = default,
    string? ErrorMessage = null)
{
    public bool IsSuccess => Status == IdentityResultStatus.Success;

    public static IdentityResult<T> Success(T value) => new(IdentityResultStatus.Success, Value: value);
    public static IdentityResult<T> NotFound(string? message = null) => new(IdentityResultStatus.NotFound, ErrorMessage: message);
    public static IdentityResult<T> Conflict(string? message = null) => new(IdentityResultStatus.Conflict, ErrorMessage: message);
    public static IdentityResult<T> InvalidInput(string message) => new(IdentityResultStatus.InvalidInput, ErrorMessage: message);
    public static IdentityResult<T> Unauthorized(string? message = null) => new(IdentityResultStatus.Unauthorized, ErrorMessage: message);
}

public sealed record IdentityResult(
    IdentityResultStatus Status,
    string? ErrorMessage = null)
{
    public bool IsSuccess => Status == IdentityResultStatus.Success;

    public static IdentityResult Success() => new(IdentityResultStatus.Success);
    public static IdentityResult NotFound(string? message = null) => new(IdentityResultStatus.NotFound, ErrorMessage: message);
    public static IdentityResult Conflict(string? message = null) => new(IdentityResultStatus.Conflict, ErrorMessage: message);
    public static IdentityResult InvalidInput(string message) => new(IdentityResultStatus.InvalidInput, ErrorMessage: message);
    public static IdentityResult Unauthorized(string? message = null) => new(IdentityResultStatus.Unauthorized, ErrorMessage: message);
}
