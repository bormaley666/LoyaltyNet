using System;
using System.Linq;
using System.Reflection;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LoyaltyNet.Infrastructure.Mediator;

/// <summary>
/// 
/// </summary>
public static class MediatorRegistrationExtensions
{
    private static readonly Type[] _handlerDefinitions =
    [
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>),
        typeof(IQueryHandler<,>)
    ];

    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddMediator(this IServiceCollection services)
    {
        services.TryAddScoped<IQueryMediator, QueryMediator>();
        services.TryAddScoped<ICommandMediator, CommandMediator>();

        return services;
    }

    /// <summary>
    /// Регистрирует все обработчики команд и запросов из сборки, содержащей указанный тип <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection RegisterMediatorHandlersFromAssemblyContaining<T>(this IServiceCollection services)
        => services.RegisterMediatorHandlersFromAssembly(typeof(T).Assembly);

    /// <summary>
    /// Регистрирует все обработчики команд и запросов из сборки, содержащей указанный тип <paramref name="type"/>
    /// </summary>
    /// <param name="services"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public static IServiceCollection RegisterMediatorHandlersFromAssemblyContaining(this IServiceCollection services, Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return services.RegisterMediatorHandlersFromAssembly(type.Assembly);
    }

    /// <summary>
    /// Регистрирует все обработчики команд и запросов из указанной сборки
    /// </summary>
    /// <param name="services"></param>
    /// <param name="assembly"></param>
    /// <returns></returns>
    public static IServiceCollection RegisterMediatorHandlersFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return services.RegisterMediatorHandlersFromAssemblies(assembly);
    }

    /// <summary>
    /// Регистрирует все обработчики команд и запросов из переданного набора сборок
    /// </summary>
    /// <param name="services"></param>
    /// <param name="assemblies"></param>
    /// <returns></returns>
    public static IServiceCollection RegisterMediatorHandlersFromAssemblies(this IServiceCollection services, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        var implementationTypes = assemblies
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var implementationType in implementationTypes)
        {
            var serviceTypes = implementationType.GetInterfaces()
                .Where(i => i.IsGenericType && _handlerDefinitions.Contains(i.GetGenericTypeDefinition()));

            foreach (var serviceType in serviceTypes)
            {
                services.TryAddScoped(serviceType, implementationType);
            }
        }

        return services;
    }
}
