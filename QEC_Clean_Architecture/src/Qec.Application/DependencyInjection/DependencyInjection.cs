using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Qec.Application.Common.Mapping.DependencyInjection;
using Qec.Application.Users.Common.Behaviors;

namespace Qec.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // first we get the compile assebly
        var assembly = typeof(DependencyInjection).Assembly;

        // now register the services
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidatorBehavior<,>));

        services.AddValidatorsFromAssembly(assembly);

        services.AddMapping();

        return services;


    }
}