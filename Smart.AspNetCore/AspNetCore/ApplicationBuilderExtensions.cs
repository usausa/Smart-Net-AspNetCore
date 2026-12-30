namespace Smart.AspNetCore;

using System.Net;
using System.Net.Sockets;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

using Smart.AspNetCore.Middleware;

public static class ApplicationBuilderExtensions
{
    //--------------------------------------------------------------------------------
    // UseWhen
    //--------------------------------------------------------------------------------

    public static IApplicationBuilder UseWhen(
        this IApplicationBuilder app,
        Func<HttpContext, bool> predicate,
        Action<IApplicationBuilder> whenConfiguration,
        Action<IApplicationBuilder> elseConfiguration)
    {
        var whenBranchBuilder = app.New();
        whenConfiguration(whenBranchBuilder);

        var elseBranchBuilder = app.New();
        elseConfiguration(elseBranchBuilder);

        return app.Use(main =>
        {
            whenBranchBuilder.Run(main);
            var whenBranch = whenBranchBuilder.Build();

            elseBranchBuilder.Run(main);
            var elseBranch = elseBranchBuilder.Build();

            return context => predicate(context) ? whenBranch(context) : elseBranch(context);
        });
    }

    //--------------------------------------------------------------------------------
    // Path restrict
    //--------------------------------------------------------------------------------

    public static IApplicationBuilder UseWhenFrom(this IApplicationBuilder builder, string path, string[]? networks, Action<IApplicationBuilder> configuration)
    {
        if ((networks is null) || (networks.Length == 0))
        {
            bool Predicate(HttpContext context) =>
                context.Request.Path.StartsWithSegments(path, StringComparison.OrdinalIgnoreCase);

            builder.UseWhen(Predicate, configuration);
        }
        else
        {
            var ipNetworks = networks
                .Select(static x =>
                {
                    if (IPNetwork.TryParse(x, out var network))
                    {
                        return network;
                    }

                    var address = IPAddress.Parse(x);
                    return new IPNetwork(address, address.AddressFamily == AddressFamily.InterNetwork ? 32 : 128);
                })
                .ToArray();

            bool Predicate(HttpContext context)
            {
                return context.Request.Path.StartsWithSegments(path, StringComparison.OrdinalIgnoreCase) &&
                       Array.Exists(ipNetworks, network => (context.Request.HttpContext.Connection.RemoteIpAddress is not null) &&
                                                           network.Contains(context.Request.HttpContext.Connection.RemoteIpAddress));
            }

            builder.UseWhen(Predicate, configuration);
        }

        return builder;
    }

    //--------------------------------------------------------------------------------
    // Request/Response dump
    //--------------------------------------------------------------------------------

    public static IApplicationBuilder UseRequestResponseDump(this IApplicationBuilder app) =>
        app.UseMiddleware<RequestResponseDumpMiddleware>();
}
