using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators = validators;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // If there are no validators for this request, just continue to the handler
            if (!_validators.Any())
            {
                return await next(cancellationToken);
            }

            // Run all validation rules
            ValidationContext<TRequest> context = new(request);
            List<ValidationFailure> failures = _validators
                .Select(v => v.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(f => f != null)
                .ToList();

            // If there are errors, throw an exception
            if (failures.Count != 0)
            {
                throw new ValidationException(failures);
            }

            // If validation passes, continue to the handler
            return await next(cancellationToken);
        }
    }
}
