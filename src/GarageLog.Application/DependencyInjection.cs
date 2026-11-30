using FluentValidation;
using GarageLog.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GarageLog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddGarageLogApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IRequestDispatcher, RequestDispatcher>();
        return services;
    }

    private sealed class RequestDispatcher(IServiceProvider serviceProvider) : IRequestDispatcher
    {
        public async Task<TResponse> SendAsync<TResponse>(
            IRequest<TResponse> request,
            CancellationToken cancellationToken = default)
        {
            await ValidateRequestAsync(request, cancellationToken);
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = serviceProvider.GetRequiredService(handlerType);
            return await ((dynamic)handler).HandleAsync((dynamic)request, cancellationToken);
        }

        private async Task ValidateRequestAsync(object request, CancellationToken cancellationToken)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
            var validators = serviceProvider.GetServices(validatorType).Cast<IValidator>().ToList();

            if (validators.Count == 0)
                return;

            var context = new ValidationContext<object>(request);

            var validationResults = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            if (failures.Count != 0)
                throw new ValidationException(failures);
        }
    }
}
