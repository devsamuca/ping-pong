using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PingPong.Test.Configurations;

public class AppConfigurationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Origin = "https://exemplo.com";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Swagger_ExposesOpenApiDocumentWithPingRoute()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        Assert.Equal("Ping Pong API", root.GetProperty("info").GetProperty("title").GetString());
        Assert.True(root.GetProperty("paths").TryGetProperty("/ping", out var ping));
        Assert.True(ping.TryGetProperty("get", out _));
    }

    [Fact]
    public async Task SwaggerUi_IsAvailable()
    {
        var response = await _client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Cors_AllowsAnyOriginOnGet()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/ping");
        request.Headers.Add("Origin", Origin);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("*", Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task CorsPreflight_AllowsGet()
    {
        var response = await SendPreflightAsync("GET");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Contains("GET", response.Headers.GetValues("Access-Control-Allow-Methods"));
    }

    [Fact]
    public async Task CorsPreflight_RejectsPost()
    {
        var response = await SendPreflightAsync("POST");

        var allowedMethods = response.Headers.GetValues("Access-Control-Allow-Methods");
        Assert.DoesNotContain("POST", allowedMethods);
        Assert.Equal(["GET"], allowedMethods);
    }

    private Task<HttpResponseMessage> SendPreflightAsync(string method)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/ping");
        request.Headers.Add("Origin", Origin);
        request.Headers.Add("Access-Control-Request-Method", method);
        return _client.SendAsync(request);
    }
}
