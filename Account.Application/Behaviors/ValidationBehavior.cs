using FluentValidation;
using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any()) return await next();

        var context = new ValidationContext<TRequest>(request);

        var results = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .ToList();

        if (failures.Count == 0) return await next();

        var errorMessages = string.Join(", ", failures.Select(f => f.ErrorMessage));

        return CreateValidationFailure(errorMessages);
    }

    // The pipeline is generic over TResponse, which is either Result or Result<T>.
    // A raw (TResponse)(object)Result.Failure(...) cast throws for Result<T>, so we
    // build the correctly-typed failure instead.
    private static TResponse CreateValidationFailure(string error)
    {
        var responseType = typeof(TResponse);

        if (responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failure = responseType.GetMethod(
                nameof(Result.Failure),
                new[] { typeof(string), typeof(ErrorType) });

            return (TResponse)failure!.Invoke(null, new object[] { error, ErrorType.Validation })!;
        }

        return (TResponse)(object)Result.Validation(error);
    }
}
