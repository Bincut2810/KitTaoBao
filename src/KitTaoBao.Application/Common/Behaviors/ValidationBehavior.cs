using System.Reflection;
using FluentValidation;
using KitTaoBao.Domain.Common;
using MediatR;

namespace KitTaoBao.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count == 0)
        {
            return await next();
        }

        var errorMessages = failures.Select(f => f.ErrorMessage).ToList();
        var responseType = typeof(TResponse);

        if (responseType == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(errorMessages);
        }

        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var innerType = responseType.GetGenericArguments()[0];
            var failureMethod = typeof(Result).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.IsGenericMethodDefinition
                            && m.Name == nameof(Result.Failure)
                            && m.GetParameters().Length == 1
                            && m.GetParameters()[0].ParameterType == typeof(IEnumerable<string>));

            var genericMethod = failureMethod.MakeGenericMethod(innerType);
            var result = genericMethod.Invoke(null, new object[] { errorMessages });
            return (TResponse)result!;
        }

        throw new ValidationException(failures);
    }
}
