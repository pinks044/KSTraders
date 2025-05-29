using Dapper;
using KSTraders.Models.Buyer;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace KSTraders.Controllers
{
    [Authorize]
    public class BuyerController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly IAntiforgery _antiforgery;
        private const int PageSize = 10;

        public BuyerController(ISqlHelper sqlHelper, IAntiforgery antiforgery)
        {
            _sqlHelper = sqlHelper;
            _antiforgery = antiforgery;
        }

        [HttpGet]
        public IActionResult BuyerIndex(string? searchTerm = null, bool? isActive = null, string sortOrder = "name_asc", int page = 1)
        {
            const int PageSize = 10;

            var parameters = new DynamicParameters();
            parameters.Add("@SearchTerm", searchTerm ?? ""); // default to empty string
            parameters.Add("@IsActive", isActive);
            parameters.Add("@SortOrder", sortOrder);
            parameters.Add("@Page", page);
            parameters.Add("@PageSize", PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var buyers = _sqlHelper.QuerySP<BuyerViewModel>("USP_GetBuyers_FilterSortPage", parameters).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            var viewModel = new BuyerListViewModel
            {
                Buyers = buyers,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
                SortOrder = sortOrder,
                IsActive = isActive,
                SearchTerm = searchTerm
            };

            return View(viewModel);
        }



        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BuyerInsertModel model)
        {
            if (ModelState[nameof(model.Name)] == null || ModelState[nameof(model.Name)].Errors.Count > 0)
            {
                return View(model);
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@Name", model.Name);
            parameters.Add("@Address1", model.Address1);
            parameters.Add("@Address2", model.Address2);
            parameters.Add("@City", model.City);
            parameters.Add("@State", model.State);
            parameters.Add("@Country", model.Country);
            parameters.Add("@Pincode", model.Pincode);
            parameters.Add("@MobileNumber", model.MobileNumber);
            parameters.Add("@AlternateNumber", model.AlternateNumber);
            parameters.Add("@GSTNumber", model.GSTNumber);
            parameters.Add("@Email", model.Email);
            parameters.Add("@CreatedBy", userId);

            _sqlHelper.ExecuteSP("USP_InsertUpdateBuyer", parameters);

            TempData["SuccessMessage"] = "Buyer created successfully.";
            return RedirectToAction(nameof(BuyerIndex));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var buyer = _sqlHelper.QuerySingleOrDefault<BuyerUpdateModel>("USP_GetBuyerById", parameters);
            if (buyer == null)
                return NotFound();

            return View(buyer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BuyerUpdateModel model)
        {
            if (ModelState[nameof(model.Name)] == null || ModelState[nameof(model.Name)].Errors.Count > 0)
            {
                return View(model);
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@Id", model.Id);
            parameters.Add("@Name", model.Name);
            parameters.Add("@Address1", model.Address1);
            parameters.Add("@Address2", model.Address2);
            parameters.Add("@City", model.City);
            parameters.Add("@State", model.State);
            parameters.Add("@Country", model.Country);
            parameters.Add("@Pincode", model.Pincode);
            parameters.Add("@MobileNumber", model.MobileNumber);
            parameters.Add("@AlternateNumber", model.AlternateNumber);
            parameters.Add("@GSTNumber", model.GSTNumber);
            parameters.Add("@Email", model.Email);
            parameters.Add("@IsActive", model.IsActive);
            parameters.Add("@CreatedBy", userId);

            _sqlHelper.ExecuteSP("USP_InsertUpdateBuyer", parameters);

            TempData["SuccessMessage"] = "Buyer updated successfully.";
            return RedirectToAction(nameof(BuyerIndex));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var buyer = _sqlHelper.QuerySingleOrDefault<BuyerViewModel>("USP_GetBuyerById", parameters);
            if (buyer == null)
                return NotFound();

            return View(buyer);
        }

        public class ToggleStatusRequest
        {
            public int Id { get; set; }
            public bool IsActive { get; set; }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus([FromBody] ToggleStatusRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request data.");

            // Assume your _sqlHelper is initialized and working
            var paramGet = new DynamicParameters();
            paramGet.Add("@Id", request.Id);

            var buyer = _sqlHelper.QuerySingleOrDefault<BuyerViewModel>("USP_GetBuyerById", paramGet);
            if (buyer == null)
                return NotFound();
            int? userId = HttpContext.Session.GetInt32("UserId");

            var paramUpdate = new DynamicParameters();
            paramUpdate.Add("@Id", request.Id);
            paramUpdate.Add("@IsActive", request.IsActive);
            paramUpdate.Add("@ModifiedBy", userId);
            // Add modified by user if you have that context

            _sqlHelper.ExecuteSP("USP_ActiveInActiveBuyer", paramUpdate);

            return Json(new
            {
                success = true,
                message = $"Buyer has been {(request.IsActive ? "activated" : "deactivated")} successfully."
            });
        }
        [HttpGet]
        public IActionResult GetAntiforgeryToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            return Json(new { token = tokens.RequestToken });
        }
    }
}
