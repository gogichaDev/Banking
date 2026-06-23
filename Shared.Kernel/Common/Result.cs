namespace Shared.Kernel.Common;

public enum ErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    protected Result(string? error, bool isSuccess, ErrorType errorType = ErrorType.Failure)
    {
        Error = error;
        IsSuccess = isSuccess;
        ErrorType = errorType;
    }

    public static Result Success() => new(null, true);
    public static Result Failure(string error) => new(error, false, ErrorType.Failure);
    public static Result Validation(string error) => new(error, false, ErrorType.Validation);
    public static Result NotFound(string error) => new(error, false, ErrorType.NotFound);
    public static Result Conflict(string error) => new(error, false, ErrorType.Conflict);

    public Result Then(Func<Result> next)
        => IsSuccess ? next() : this;
    public Result<TTResult> Then<TTResult>(Func<Result<TTResult>> next)
       => IsSuccess ? next() : Result<TTResult>.Failure(Error!, ErrorType);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(T? value, string? error, bool isSuccess, ErrorType errorType = ErrorType.Failure)
        : base(error, isSuccess, errorType)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(value, null, true);
    public static new Result<T> Failure(string error) => new(default, error, false, ErrorType.Failure);
    public static Result<T> Failure(string error, ErrorType errorType) => new(default, error, false, errorType);
    public static new Result<T> Validation(string error) => new(default, error, false, ErrorType.Validation);
    public static new Result<T> NotFound(string error) => new(default, error, false, ErrorType.NotFound);
    public static new Result<T> Conflict(string error) => new(default, error, false, ErrorType.Conflict);
}
