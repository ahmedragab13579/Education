using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Common.Behaviors
{
    public class ValidationPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationPipelineBehavior(IEnumerable<IValidator<TRequest>> validators)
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
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if (failures.Count != 0)
            {
                var errorDetails = string.Join("; ", failures.Select(f => $"{f.PropertyName}: {f.ErrorMessage}"));
                Console.WriteLine($"[VALIDATION_ERROR]: {errorDetails}");
                return CreateValidationResult<TResponse>(AppMessageCodes.VALIDATION_ERROR, ErrorType.Validation);
            }

            return await next();
        }

        private static TResponse CreateValidationResult<T>(AppMessageCodes code, ErrorType errorType)
        {
            var resultType = typeof(T);

            if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var dataType = resultType.GetGenericArguments()[0];
                var failMethod = typeof(Result<>)
                    .MakeGenericType(dataType)
                    .GetMethod(nameof(Result<object>.Fail), new[] { typeof(AppMessageCodes), typeof(ErrorType) });

                if (failMethod != null)
                {
                    return (TResponse)failMethod.Invoke(null, new object[] { code, errorType })!;
                }
            }

            throw new ValidationException("Validation failed");
        }
    }
}
