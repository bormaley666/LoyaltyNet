using System;
using System.Linq;
using System.Reflection;
using LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LoyaltyNet.Infrastructure.BackgroundJobs;

public static class BackgroundJobsRegistrationExtensions
{
    private static readonly Type _handlerTypeDefinition = typeof(IBackgroundJobHandler<>);
    private static readonly Type _recurringJobType = typeof(IBackgroundRecurringJob);

    public static IServiceCollection AddBackgroundJobs(this IServiceCollection services, Action<BackgroundJobsBuilder> setupAction)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(setupAction);

        if (services.Any(descriptor => descriptor.ServiceType == typeof(IBackgroundJobScheduler)))
        {
            throw new InvalidOperationException(
                $"{nameof(IBackgroundJobScheduler)} has already been registered");
        }

        var builder = new BackgroundJobsBuilder(services);
        setupAction(builder);

        builder.Services.AddSingleton<IBackgroundJobScheduler, BackgroundJobScheduler>();

        return services;
    }

    /// <summary>
    /// Регистрирует все обработчики фоновых задач (<see cref="IBackgroundJobHandler{TJob}"/>) из сборки, содержащей указанный тип <typeparamref name="T"/>
    /// </summary>
    public static IServiceCollection RegisterJobHandlersFromAssemblyContaining<T>(this IServiceCollection services)
        => services.RegisterJobHandlersFromAssembly(typeof(T).Assembly);

    /// <summary>
    /// Регистрирует все обработчики фоновых задач (<see cref="IBackgroundJobHandler{TJob}"/>) из сборки, содержащей указанный тип <paramref name="type"/>
    /// </summary>
    public static IServiceCollection RegisterJobHandlersFromAssemblyContaining(this IServiceCollection services, Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return services.RegisterJobHandlersFromAssembly(type.Assembly);
    }

    /// <summary>
    /// Регистрирует все обработчики фоновых задач (<see cref="IBackgroundJobHandler{TJob}"/>) из указанной сборки
    /// </summary>
    public static IServiceCollection RegisterJobHandlersFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        return services.RegisterJobHandlersFromAssemblies(assembly);
    }

    /// <summary>
    /// Регистрирует все обработчики фоновых задач (<see cref="IBackgroundJobHandler{TJob}"/>) из переданного набора сборок
    /// </summary>
    public static IServiceCollection RegisterJobHandlersFromAssemblies(this IServiceCollection services, params Assembly[] assemblies)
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
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == _handlerTypeDefinition);

            foreach (var serviceType in serviceTypes)
            {
                services.TryAddScoped(serviceType, implementationType);
            }
        }

        return services;
    }

    /// <summary>
    /// Регистрирует все повторяющиеся фоновые задачи (<see cref="IBackgroundRecurringJob"/>) из сборки, содержащей указанный тип <typeparamref name="T"/>
    /// </summary>
    public static IServiceCollection RegisterRecurringJobsFromAssemblyContaining<T>(this IServiceCollection services)
        => services.RegisterRecurringJobsFromAssembly(typeof(T).Assembly);

    /// <summary>
    /// Регистрирует все повторяющиеся фоновые задачи (<see cref="IBackgroundRecurringJob"/>) из сборки, содержащей указанный тип <paramref name="type"/>
    /// </summary>
    public static IServiceCollection RegisterRecurringJobsFromAssemblyContaining(this IServiceCollection services, Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return services.RegisterRecurringJobsFromAssembly(type.Assembly);
    }

    /// <summary>
    /// Регистрирует все повторяющиеся фоновые задачи (<see cref="IBackgroundRecurringJob"/>) из указанной сборки
    /// </summary>
    public static IServiceCollection RegisterRecurringJobsFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        return services.RegisterRecurringJobsFromAssemblies(assembly);
    }

    /// <summary>
    /// Регистрирует все повторяющиеся фоновые задачи (<see cref="IBackgroundRecurringJob"/>) из переданного набора сборок
    /// </summary>
    public static IServiceCollection RegisterRecurringJobsFromAssemblies(this IServiceCollection services, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        var implementationTypes = assemblies
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                        && _recurringJobType.IsAssignableFrom(t));

        foreach (var implementationType in implementationTypes)
        {
            services.TryAddScoped(implementationType);
            services.TryAddEnumerable(ServiceDescriptor.Scoped(_recurringJobType, implementationType));
        }

        return services;
    }
}
