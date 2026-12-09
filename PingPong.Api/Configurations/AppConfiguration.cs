using PingPong.Api.Endpoints;

namespace PingPong.Api.Configurations;

public static class AppConfiguration
{
    public static WebApplication ConfigureApp(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseCors();
        app.MapPingPongEndpoints();
        return app;
    }
}
