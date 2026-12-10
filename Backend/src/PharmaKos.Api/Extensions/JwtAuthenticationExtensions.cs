using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using PharmaKos.Api.Contracts;
using PharmaKos.Infrastructure.Security;

namespace PharmaKos.Api.Extensions;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters =
                    JwtTokenService.CreateValidationParameters(jwt.Value.AccessTokenSecret);
                bearer.Events = new JwtBearerEvents
                {
                    OnChallenge = WriteUnauthorizedAsync,
                    OnForbidden = WriteForbiddenAsync
                };
            });

        return services;
    }

    private static Task WriteUnauthorizedAsync(JwtBearerChallengeContext context)
    {
        context.HandleResponse();

        var message = context.AuthenticateFailure is null
            ? "Access token is required"
            : "Invalid or expired token";

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

        return context.Response.WriteAsJsonAsync(new MessageResponse(message));
    }

    private static Task WriteForbiddenAsync(ForbiddenContext context) =>
        context.Response.WriteAsJsonAsync(
            new MessageResponse("You do not have permission to access this resource"));
}
