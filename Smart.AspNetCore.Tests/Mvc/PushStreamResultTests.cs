namespace Smart.AspNetCore.Mvc;

using System.Text;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;

public sealed class PushStreamResultTests
{
    [Fact]
    public async Task CallbackWritesResponseBody()
    {
        var context = CreateContext(CancellationToken.None);
        var result = new PushStreamResult("text/csv", "data.csv", static stream => stream.WriteAsync("1,2"u8.ToArray()).AsTask());

        await result.ExecuteResultAsync(context);

        Assert.Equal("1,2", Encoding.UTF8.GetString(((MemoryStream)context.HttpContext.Response.Body).ToArray()));
        Assert.Equal("text/csv", context.HttpContext.Response.ContentType);
    }

    [Fact]
    public async Task CallbackReceivesRequestAborted()
    {
        using var cts = new CancellationTokenSource();
        var context = CreateContext(cts.Token);
        var received = CancellationToken.None;
        var result = new PushStreamResult("text/csv", "data.csv", (_, cancellationToken) =>
        {
            received = cancellationToken;
            return Task.CompletedTask;
        });

        await result.ExecuteResultAsync(context);

        Assert.Equal(cts.Token, received);
    }

    private static ActionContext CreateContext(CancellationToken requestAborted)
    {
        var httpContext = new DefaultHttpContext
        {
            RequestAborted = requestAborted,
            Response = { Body = new MemoryStream() }
        };
        return new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
    }
}
