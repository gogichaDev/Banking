using Shared.Kernel.Common;

namespace Shared.Kernel.Guard;

public class Guard
{
    public static Result AgainstNull<T>(T? value, string message)
        => value is null ? Result.Failure(message) : Result.Success();
    public static Result AgainstNegative(decimal value, string message)
        => value < 0 ? Result.Failure(message) : Result.Success();
    public static Result AgainstMismatch<T>(T value1, T value2, string message)
        => !value1!.Equals(value2) ? Result.Failure(message) : Result.Success();

    public static Result AgainstInvalidAmount(decimal value, string message)
        => value <= 0 ? Result.Failure(message) : Result.Success();
    public static Result AgainstEmptyGuid(Guid value, string message)
        => value == Guid.Empty ? Result.Failure(message) : Result.Success();
    public static Result AgainstNullOrEmpty(string value, string message)
        => string.IsNullOrWhiteSpace(value) ? Result.Failure(message) : Result.Success();
}