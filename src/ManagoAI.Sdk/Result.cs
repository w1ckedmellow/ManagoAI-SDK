namespace ManagoAI.Sdk;

public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, ManagoError? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public ManagoError? Error { get; }

    public static Result<T> Success(T value) => new Result<T>(true, value, null);
    public static Result<T> Failure(ManagoError error) => new Result<T>(false, default, error);
}

public sealed class ManagoError
{
    public ManagoError(ManagoErrorKind kind, string message, int? statusCode = null, string? responseBody = null)
    {
        Kind = kind;
        Message = message;
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    public ManagoErrorKind Kind { get; }
    public string Message { get; }
    public int? StatusCode { get; }
    public string? ResponseBody { get; }
}

public enum ManagoErrorKind
{
    Validation,
    Transport,
    Http,
    Api,
    Serialization
}
