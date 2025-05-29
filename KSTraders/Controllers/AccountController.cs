using Dapper;
using KSTraders.Models.Resources;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

public class AccountController : Controller
{
    private readonly ISqlHelper _sqlHelper;

    public AccountController(ISqlHelper sqlHelper)
    {
        _sqlHelper = sqlHelper;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            // User is already authenticated, redirect them to home/dashboard
            return RedirectToAction("Index", "Home");
        }

        return View();
    }


    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginUserModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string hashedPassword = PasswordHelper.ComputeSha256Hash(model.Password);

        var parameters = new DynamicParameters();
        parameters.Add("@UserName", model.UserName.Trim(), DbType.String);
        parameters.Add("@Password", hashedPassword, DbType.String);

        var result = _sqlHelper.QuerySingleOrDefault<(int Status, int UserId)>("USP_ValidateUserLogin", parameters);

        if (result == default)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
        }

        switch (result.Status)
        {
            case 1:
                // ✅ Successful login: create authentication cookie

                // Create claims
                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.UserName.Trim()),
                new Claim("UserId", result.UserId.ToString())
            };

                var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10)
                };

                var principal = new ClaimsPrincipal(claimsIdentity);

                // ✅ Sign in the user
                await HttpContext.SignInAsync("MyCookieAuth", principal, authProperties);

                // Optional: set session too
                HttpContext.Session.SetInt32("UserId", result.UserId);

                TempData["SuccessMessage"] = "Login successful!";
                return RedirectToAction("Index", "Home");

            case 2:
                ModelState.AddModelError(string.Empty, "Account is inactive.");
                break;

            case 3:
                ModelState.AddModelError(string.Empty, "Account is locked.");
                break;

            default:
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                break;
        }

        return View(model);
    }


    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MyCookieAuth");
        TempData["Message"] = "You have been logged out.";
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}
