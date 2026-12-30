namespace Smart.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

public sealed class PushStreamResult : FileResult
{
    private readonly Func<Stream, CancellationToken, Task> callback;

    private readonly string filename;

    public PushStreamResult(string contentType, string filename, Func<Stream, Task> callback)
        : this(contentType, filename, (stream, _) => callback(stream))
    {
    }

    public PushStreamResult(string contentType, string filename, Func<Stream, CancellationToken, Task> callback)
        : base(contentType)
    {
        this.callback = callback;
        this.filename = filename;
    }

    public override Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        var contentDisposition = new ContentDispositionHeaderValue("attachment");
        contentDisposition.SetHttpFileName(filename);
        response.Headers.ContentDisposition = contentDisposition.ToString();
        response.ContentType = ContentType;
        return callback(response.Body, context.HttpContext.RequestAborted);
    }
}
