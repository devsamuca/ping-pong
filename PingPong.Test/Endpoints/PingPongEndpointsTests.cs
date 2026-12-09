using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PingPong.Api.Responses;

namespace PingPong.Test.Endpoints;

public class PingPongEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Ping_ReturnsOkWithJson()
    {
        var response = await _client.GetAsync("/ping");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Ping_ReturnsPongResponse()
    {
        var before = DateTime.Now;

        var body = await _client.GetFromJsonAsync<PingResponse>("/ping");

        var after = DateTime.Now;
        Assert.NotNull(body);
        Assert.Equal("Pong!", body.Message);
        Assert.True(body.ElapsedTime >= 0);
        Assert.InRange(body.RequestDate, before, after);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Ping_WithUnsupportedMethod_ReturnsMethodNotAllowed(string method)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), "/ping");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task UnknownRoute_ReturnsNotFoundAsProblemDetails()
    {
        var response = await _client.GetAsync("/nao-existe");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
