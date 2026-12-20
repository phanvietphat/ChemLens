namespace ChemLens.Shared;

public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Message = null,
    IReadOnlyDictionary<string, string[]>? Errors = null,
    string? ErrorCode = null);

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string? message = null) =>
        new(true, data, message);

    public static ApiResponse<T> Fail<T>(
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null) =>
        new(false, default, message, errors);

    public static ApiResponse<T> Fail<T>(string message, string errorCode) =>
        new(false, default, message, ErrorCode: errorCode);
}
