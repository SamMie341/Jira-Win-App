using MyJira.Application.Interfaces;

namespace MyJira.Api.Endpoints;

public static class AuthEndpoints
{
    public record RegisterRequest(string Username, string DisplayName, string Password);
    public record LoginRequest(string Username, string Password);

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth").WithTags("Auth");

        auth.MapPost("/register", async (RegisterRequest request, IAuthService authService) =>
        {
            var result = await authService.RegisterAsync(request.Username, request.DisplayName, request.Password);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        }).AllowAnonymous();

        auth.MapPost("/login", async (LoginRequest request, IAuthService authService) =>
        {
            var result = await authService.LoginAsync(request.Username, request.Password);
            return result.Success ? Results.Ok(result) : Results.Json(result, statusCode: StatusCodes.Status401Unauthorized);
        }).AllowAnonymous();

        app.MapGet("/api/users", async (IAuthService authService) =>
            Results.Ok(await authService.GetUsersAsync()))
            .RequireAuthorization()
            .WithTags("Users");

        return app;
    }
}
