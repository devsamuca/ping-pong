using Microsoft.OpenApi;

namespace PingPong.Api.Configurations;

public static class BuilderConfiguration
{
    public static WebApplicationBuilder ConfigureBuilder(this WebApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Ping Pong API",
                Version = "v1",
                Description = "A simple Ping Pong API"
            });
        });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policyBuilder =>
            {
                policyBuilder.AllowAnyOrigin()
                    .WithMethods("GET")
                    .WithHeaders("Accept", "Content-Type");
            });
        });

        return builder;
    }
}
