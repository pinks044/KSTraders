using Microsoft.AspNetCore.Builder;
namespace KSTraders.Middleware
{
    public static class RequireLoginMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequireLogin(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequireLoginMiddleware>();
        }
    }
}