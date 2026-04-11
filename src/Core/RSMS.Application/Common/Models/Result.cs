namespace RSMS.Application.Common.Models;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? ErrorMessage { get; }
    public List<string> Errors { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? data, string? errorMessage, List<string>? errors, int statusCode)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
        Errors = errors ?? [];
        StatusCode = statusCode;
    }

    public static Result<T> Success(T data) =>
        new(true, data, null, null, 200);

    public static Result<T> Failure(string error, int statusCode = 400) =>
        new(false, default, error, [error], statusCode);

    public static Result<T> NotFound(string message) =>
        new(false, default, message, [message], 404);
}
