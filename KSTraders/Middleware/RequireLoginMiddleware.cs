public class RequireLoginMiddleware
{
    private readonly RequestDelegate _next;

    public RequireLoginMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";

        // Allow anonymous access to login, static files, and errors
        if (!path.StartsWith("/Account", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("/css", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("/js", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("/lib", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("/images", StringComparison.OrdinalIgnoreCase) &&
            !path.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase))
        {
            var userId = context.Session.GetInt32("UserId");
            if (userId == null)
            {
                context.Response.Redirect("/Account/Login");
                return;
            }
        }

        await _next(context); // Important!
    }
}
