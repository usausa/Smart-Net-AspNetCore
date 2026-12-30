namespace Smart.AspNetCore.ModelBinding;

using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using Smart.Text.Japanese;

//--------------------------------------------------------------------------------
// Models
//--------------------------------------------------------------------------------

public sealed record KanaRecordRequest([KanaConvert(KanaOption.HankanaToKatakana)] string? Name);

public sealed class KanaHeaderRequest
{
    [FromHeader(Name = "X-Name")]
    [KanaConvert(KanaOption.HankanaToKatakana)]
    public string? Name { get; set; }
}

public sealed class KanaBodyRequest
{
    [FromBody]
    [KanaConvert(KanaOption.HankanaToKatakana)]
    public string? Name { get; set; }
}

public sealed class KanaEmptyRequest
{
    [KanaConvert(KanaOption.HankanaToKatakana)]
    public string? Name { get; set; }

    [DisplayFormat(ConvertEmptyStringToNull = false)]
    [KanaConvert(KanaOption.HankanaToKatakana)]
    public string? Keep { get; set; }
}

[Route("[controller]/[action]")]
public sealed class KanaSourceController : ControllerBase
{
    [HttpGet]
    public IActionResult Parameter([KanaConvert(KanaOption.HankanaToKatakana)] string? name) => Ok(new { name });

    [HttpGet("{name}")]
    public IActionResult RouteParameter([KanaConvert(KanaOption.HankanaToKatakana)] string? name) => Ok(new { name });

    [HttpGet]
    public IActionResult Record([FromQuery] KanaRecordRequest request) => Ok(new { request.Name });

    [HttpGet]
    public IActionResult Header(KanaHeaderRequest request) => Ok(new { request.Name });

    [HttpGet]
    public IActionResult HeaderParameter([FromHeader(Name = "X-Name")][KanaConvert(KanaOption.HankanaToKatakana)] string? name) => Ok(new { name });

    [HttpPost]
    public IActionResult Body(KanaBodyRequest request) => Ok(new { request.Name });

    [HttpGet]
    public IActionResult EmptyValue([FromQuery] KanaEmptyRequest request) => Ok(new { request.Name, request.Keep });
}

//--------------------------------------------------------------------------------
// Tests
//--------------------------------------------------------------------------------

public sealed class KanaConvertBindingSourceTests
{
    private const string EncodedHankana = "%EF%BD%B1%EF%BD%B2%EF%BD%B3";

    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services
            .AddControllers()
            .AddApplicationPart(typeof(KanaSourceController).Assembly)
            .AddKanaConvertModelBinder();

        var app = builder.Build();
        app.MapControllers();
        app.StartAsync().GetAwaiter().GetResult();

        return app.GetTestClient();
    }

    [Theory]
    [InlineData("Parameter?name=" + EncodedHankana)]
    [InlineData("RouteParameter/" + EncodedHankana)]
    [InlineData("Record?Name=" + EncodedHankana)]
    public async Task WhenParameterHasAttributeThenValueIsConverted(string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/KanaSource/" + path, UriKind.Relative));

        var json = await SendAsync(request);

        Assert.Equal("アイウ", json.GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("Header")]
    [InlineData("HeaderParameter")]
    public async Task WhenHeaderHasAttributeThenValueIsConverted(string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/KanaSource/" + path, UriKind.Relative));
        request.Headers.TryAddWithoutValidation("X-Name", "ｱｲｳ");

        var json = await SendAsync(request);

        Assert.Equal("アイウ", json.GetProperty("name").GetString());
    }

    [Fact]
    public async Task WhenBodyHasAttributeThenValueIsBoundWithoutConversion()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri("/KanaSource/Body", UriKind.Relative));
        request.Content = JsonContent.Create("ｱｲｳ");

        var json = await SendAsync(request);

        Assert.Equal("ｱｲｳ", json.GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("%20", " ")]
    public async Task WhenValueIsEmptyThenNullIsBoundUnlessDisabled(string value, string expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"/KanaSource/EmptyValue?Name={value}&Keep={value}", UriKind.Relative));

        var json = await SendAsync(request);

        Assert.Equal(JsonValueKind.Null, json.GetProperty("name").ValueKind);
        Assert.Equal(expected, json.GetProperty("keep").GetString());
    }

    private static async Task<JsonElement> SendAsync(HttpRequestMessage request)
    {
        var ct = TestContext.Current.CancellationToken;
        var response = await Client.SendAsync(request, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(ct).ConfigureAwait(false);
    }
}
