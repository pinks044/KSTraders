using Microsoft.AspNetCore.Builder;

public static class RequireLoginMiddlewareExtensions
{
    public static IApplicationBuilder UseRequireLogin(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequireLoginMiddleware>();
    }
}
