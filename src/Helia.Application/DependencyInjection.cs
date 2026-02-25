using System.Reflection;
using FluentValidation;
using Helia.Application.Features.Mapping;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Helia.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) //this => Macht die Methode zu einer Extension Method auf IServiceCollection
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly())
        );
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}

/* Das Schlüsselwort this :
1. Das Schlüsselwort this verweist auf das aktuelle Objekt, in dem du dich befindest.
2. Wird auch bei Extension Methods verwendet, um anzugeben, welches Objekt erweitert wird. */
