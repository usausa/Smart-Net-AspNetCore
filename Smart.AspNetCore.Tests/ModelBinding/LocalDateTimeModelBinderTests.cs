namespace Smart.AspNetCore.ModelBinding;

using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

//--------------------------------------------------------------------------------
// Models
//--------------------------------------------------------------------------------

public sealed class LocalDateTimeRequest
{
    public DateTime Date { get; set; }

    public DateTime? OptionalDate { get; set; }
}

[Route("[controller]")]
public sealed class LocalDateTimeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get([FromQuery] LocalDateTimeRequest request) => Ok(new
    {
        request.Date,
        Kind = request.Date.Kind.ToString(),
        request.OptionalDate,
        Errors = ModelState.Where(static x => x.Value!.Errors.Count > 0).ToDictionary(static x => x.Key, static x => x.Value!.Errors[0].ErrorMessage)
    });
}

//--------------------------------------------------------------------------------
// Tests
//--------------------------------------------------------------------------------

public sealed class LocalDateTimeModelBinderTests
{
    private static readonly HttpClient LocalClient = CreateClient(true);

    private static readonly HttpClient DefaultClient = CreateClient(false);

    private static HttpClient CreateClient(bool useLocal)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services
            .AddControllers(options =>
            {
                if (useLocal)
                {
                    options.ModelBinderProviders.Insert(0, new LocalDateTimeModelBinderProvider());
                }
            })
            .AddApplicationPart(typeof(LocalDateTimeController).Assembly);

        var app = builder.Build();
        app.MapControllers();
        app.StartAsync().GetAwaiter().GetResult();

        return app.GetTestClient();
    }

    [Fact]
    public async Task WhenValueIsValidThenLocalDateTimeIsBound()
    {
        var json = await GetAsync(LocalClient, "Date=2026-01-02T03:04:05&OptionalDate=2026-01-02");

        Assert.Equal(new DateTime(2026, 1, 2, 3, 4, 5), json.GetProperty("date").GetDateTime());
        Assert.Equal("Local", json.GetProperty("kind").GetString());
        Assert.Equal(new DateTime(2026, 1, 2), json.GetProperty("optionalDate").GetDateTime());
        Assert.Empty(json.GetProperty("errors").EnumerateObject());
    }

    [Fact]
    public async Task WhenOptionalValueIsEmptyThenNullIsBoundWithoutError()
    {
        var json = await GetAsync(LocalClient, "OptionalDate=");

        Assert.Equal(JsonValueKind.Null, json.GetProperty("optionalDate").ValueKind);
        Assert.Empty(json.GetProperty("errors").EnumerateObject());
    }

    [Theory]
    [InlineData("Date=abc", "date")]
    [InlineData("Date=", "date")]
    [InlineData("OptionalDate=abc", "optionalDate")]
    public async Task WhenValueIsInvalidThenErrorIsSameAsDefaultBinder(string query, string key)
    {
        var json = await GetAsync(LocalClient, query);
        var expected = await GetAsync(DefaultClient, query);

        var error = Assert.Single(json.GetProperty("errors").EnumerateObject());
        Assert.Equal(key, error.Name, ignoreCase: true);
        Assert.Equal(expected.GetProperty("errors").GetRawText(), json.GetProperty("errors").GetRawText());
    }

    private static async Task<JsonElement> GetAsync(HttpClient client, string query)
    {
        var ct = TestContext.Current.CancellationToken;
        var response = await client.GetAsync(new Uri("/LocalDateTime?" + query, UriKind.Relative), ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(ct).ConfigureAwait(false);
    }
}
