using System.Diagnostics;
using PingPong.Api.Responses;

namespace PingPong.Api.Endpoints;

public static class PingPongEndpoints
{
    public static void MapPingPongEndpoints(this WebApplication app)
    {
        var pingPongGroup = app.MapGroup("/pingpong")
            .WithTags("PingPong");

        pingPongGroup.MapGet("/ping", () =>
            {
                var stopwatch = Stopwatch.StartNew();
                var date = DateTime.Now;
                stopwatch.Stop();
                return Results.Ok(new PingResponse("Pong!", stopwatch.ElapsedMilliseconds, date));
            })
            .WithName("Ping")
            .WithSummary("Returns a simple pong response with timing information.")
            .Produces<PingResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}
