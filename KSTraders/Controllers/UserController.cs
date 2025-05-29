using Dapper;
using KSTraders.Models.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;

namespace KSTraders.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly ISqlHelper _sqlHelper;

        public UserController(ISqlHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        // 🔹 View All Users
        public IActionResult Index()
        {
            var users = _sqlHelper.QuerySP<UserViewModel>("USP_GetUsers", null);
            return View(users);
        }

        // 🔹 Create User - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 🔹 Create User - POST
        [HttpPost]
        public IActionResult Create(UserInsertModel model)
        {   

            if (!ModelState.IsValid)
                return View(model);
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            var parameters = new DynamicParameters();
            parameters.Add("@FirstName", model.FirstName);
            parameters.Add("@LastName", model.LastName);
            parameters.Add("@UserName", model.UserName);
            parameters.Add("@Password", PasswordHelper.ComputeSha256Hash(model.Password));
            parameters.Add("@Email", model.Email);
            parameters.Add("@DOB", model.DOB);
            parameters.Add("@CreatedBy", model.CreatedBy);

            _sqlHelper.ExecuteSP("USP_InsertUpdateUser", parameters);
            TempData["SuccessMessage"] = "User Created successfully.";
            return RedirectToAction("Index");
        }

        // 🔹 Edit User - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id);

            var user = _sqlHelper.QuerySingleOrDefault<UserUpdateModel>("USP_GetUserById", parameters);
            if (user == null)
                return NotFound();
            // DO NOT send hashed password to view
            user.Password = string.Empty;
            return View(user);
        }

        // 🔹 Edit User - POST
        [HttpPost]
        public IActionResult Edit(UserUpdateModel model)
        {
            if (model.UserId > 0 && string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.Remove(nameof(model.Password));
            }

            if (!ModelState.IsValid)
                return View(model);

            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", model.UserId);
            parameters.Add("@FirstName", model.FirstName);
            parameters.Add("@LastName", model.LastName);
            parameters.Add("@UserName", model.UserName);
            parameters.Add("@Email", model.Email);
            parameters.Add("@DOB", model.DOB);
            parameters.Add("@IsActive", model.IsActive);
            parameters.Add("@IsLocked", model.IsLocked);
            parameters.Add("@CreatedBy", currentUserId);

            // Only encrypt and pass password if it's provided
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var encryptedPassword = PasswordHelper.ComputeSha256Hash(model.Password);
                parameters.Add("@Password", encryptedPassword);
            }
            _sqlHelper.ExecuteSP("USP_InsertUpdateUser", parameters);
            TempData["SuccessMessage"] = "User Updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: User/Details/5
        public IActionResult Details(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id, DbType.Int32);

            var user = _sqlHelper.QuerySingleOrDefault<UserViewModel>("USP_GetUserById", parameters);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: User/Delete/5
        public IActionResult Delete(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id, DbType.Int32);

            var user = _sqlHelper.QuerySingleOrDefault<UserViewModel>("USP_GetUserById", parameters);

            if (user == null)
            {
                return NotFound();
            }

            return View(user); // Show confirmation view
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id, DbType.Int32);

            _sqlHelper.ExecuteSP("USP_DeleteUser", parameters);
            TempData["SuccessMessage"] = "User deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}
