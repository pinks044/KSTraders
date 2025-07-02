
using Microsoft.AspNetCore.Authentication;

namespace KSTraders.Middleware
{
    public class RequireLoginMiddleware
    {
        private readonly RequestDelegate _next;

        public RequireLoginMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();

            // Allow public paths
            if (path.StartsWith("/account/login") || path.StartsWith("/account/accessdenied"))
            {
                await _next(context);
                return;
            }

            var userId = context.Session.GetInt32("UserId");

            // ❗ If cookie exists but session is expired, clear cookie
            if (context.User.Identity?.IsAuthenticated == true && userId == null)
            {
                await context.SignOutAsync("MyCookieAuth");
                context.Response.Redirect("/Account/Login");
                return;
            }

            await _next(context);
        }
    }

}
