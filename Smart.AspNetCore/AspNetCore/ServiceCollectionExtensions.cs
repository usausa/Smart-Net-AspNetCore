namespace Smart.AspNetCore;

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Smart.AspNetCore.Filters;
using Smart.AspNetCore.Middleware;

public static class ServiceCollectionExtensions
{
    //--------------------------------------------------------------------------------
    // Time logging
    //--------------------------------------------------------------------------------

    public static IServiceCollection AddTimeLogging(this IServiceCollection services)
    {
        services.AddOptions();
        services.TryAddSingleton<TimeLoggingFilter>();
        return services;
    }

    public static IServiceCollection AddTimeLogging(this IServiceCollection services, Action<TimeLoggingOptions> setupAction)
    {
        services.AddTimeLogging();
        services.Configure(setupAction);
        return services;
    }

    public static IFilterMetadata AddTimeLogging(this FilterCollection filters)
    {
        return filters.AddService<TimeLoggingFilter>();
    }

    //--------------------------------------------------------------------------------
    // Request/Response dump
    //--------------------------------------------------------------------------------

    public static IServiceCollection AddRequestResponseDump(this IServiceCollection services)
    {
        services.AddOptions<RequestResponseDumpOptions>();
        return services;
    }

    public static IServiceCollection AddRequestResponseDump(this IServiceCollection services, Action<RequestResponseDumpOptions> configure)
    {
        services.AddOptions<RequestResponseDumpOptions>().Configure(configure);
        return services;
    }
}
