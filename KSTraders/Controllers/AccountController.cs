using Dapper;
using KSTraders.Models.Resources;
using Microsoft.AspNetCore.Mvc;
using System.Data;

public class AccountController : Controller
{
    private readonly ISqlHelper _sqlHelper;

    public AccountController(ISqlHelper sqlHelper)
    {
        _sqlHelper = sqlHelper;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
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
                // Successful login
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
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}
