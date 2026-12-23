
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Api.Contracts;
using PharmaKos.Api.ErrorHandling;

namespace PharmaKos.Api.Extensions;

public static class ApiExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        var frontendOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(cors => cors.AddDefaultPolicy(policy => policy
            .WithOrigins(frontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

        services.AddExceptionHandler<PharmaKosExceptionHandler>();
        services.AddProblemDetails();

        services.AddControllers()
            .AddJsonOptions(json =>
                json.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower)
            .ConfigureApiBehaviorOptions(behavior =>
                behavior.InvalidModelStateResponseFactory = CreateInvalidRequestResponse);

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }

    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseExceptionHandler();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }

    private static BadRequestObjectResult CreateInvalidRequestResponse(ActionContext context)
    {
        var field = context.ModelState.Keys.FirstOrDefault(key => key.StartsWith("$.", StringComparison.Ordinal));
        var message = field is null ? "The request body is missing or invalid" : $"Invalid value for {field[2..]}";

        return new BadRequestObjectResult(new MessageResponse(message));
    }
}
