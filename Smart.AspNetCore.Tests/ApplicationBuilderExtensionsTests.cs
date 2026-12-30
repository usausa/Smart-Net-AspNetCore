namespace Smart.AspNetCore;

using System.Net;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

public sealed class ApplicationBuilderExtensionsTests
{
    [Theory]
    [InlineData("192.168.0.0/24", "/admin", "192.168.0.10", true)]
    [InlineData("192.168.0.0/24", "/admin", "::ffff:192.168.0.10", true)]
    [InlineData("192.168.0.0/24", "/admin", "192.168.1.10", false)]
    [InlineData("192.168.0.0/24", "/other", "192.168.0.10", false)]
    [InlineData("192.168.0.10", "/admin/list", "192.168.0.10", true)]
    [InlineData("192.168.0.10", "/admin", "192.168.0.11", false)]
    [InlineData("::1", "/admin", "::1", true)]
    [InlineData(null, "/admin", "10.0.0.1", true)]
    [InlineData(null, "/other", "10.0.0.1", false)]
    public async Task UseWhenFromMatchesPathAndNetwork(string? network, string path, string address, bool expected)
    {
        await using var provider = new ServiceCollection().BuildServiceProvider();
        var builder = new ApplicationBuilder(provider);
        var matched = false;
        builder.UseWhenFrom("/admin", network is null ? null : [network], branch => branch.Use(next => context =>
        {
            matched = true;
            return next(context);
        }));
        builder.Run(static _ => Task.CompletedTask);

        var context = new DefaultHttpContext
        {
            Request = { Path = path },
            Connection = { RemoteIpAddress = IPAddress.Parse(address) }
        };
        await builder.Build()(context);

        Assert.Equal(expected, matched);
    }
}
