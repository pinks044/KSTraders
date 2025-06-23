using Dapper;
using KSTraders.Models.Supplier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace KSTraders.Controllers
{
    public class SupplierController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly ILogger<SupplierController> _logger;


        public SupplierController(ILogger<SupplierController> logger, ISqlHelper sqlHelper)
        {
            _logger = logger;
            _sqlHelper = sqlHelper;
        }

        // GET: Supplier
        public IActionResult Index()
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierName", null);
            parameters.Add("@PhoneNumber", null);
            parameters.Add("@Email", null);
            parameters.Add("@City", null);
            parameters.Add("@IsActive", "true"); // default Active records

            var supplierList = _sqlHelper.QuerySP<SupplierModel>("USP_GetSupplierList_GetFiltered", parameters);
            return View(supplierList);
        }

        public IActionResult FilterSupplier(string SupplierName, string PhoneNumber, string Email, string City, string IsActive)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierName", SupplierName);
            parameters.Add("@PhoneNumber", PhoneNumber);
            parameters.Add("@Email", Email);
            parameters.Add("@City", City);
            parameters.Add("@IsActive", IsActive);

            var supplierList = _sqlHelper.QuerySP<SupplierModel>("USP_GetSupplierList_GetFiltered", parameters);
            return PartialView("_SupplierGridPartial", supplierList);
        }



        // GET: Supplier/CreateOrEdit
        [HttpGet]
        public IActionResult CreateOrEdit(int? id)
        {
            SupplierModel model = new SupplierModel();

            if (id.HasValue && id.Value > 0)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SupplierID", id.Value);

                model = _sqlHelper.QuerySingleOrDefault<SupplierModel>("USP_GetSupplierById", parameters);
            }

            return View(model);
        }

        // POST: Supplier/CreateOrEdit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrEdit(SupplierModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int? userId = HttpContext.Session.GetInt32("UserId");

                    var parameters = new DynamicParameters();
                    parameters.Add("@SupplierID", model.SupplierID, DbType.Int32, ParameterDirection.InputOutput);
                    parameters.Add("@SupplierName", model.SupplierName);
                    parameters.Add("@Address1", model.Address1);
                    parameters.Add("@Address2", model.Address2);
                    parameters.Add("@City", model.City);
                    parameters.Add("@State", model.State);
                    parameters.Add("@Zipcode", model.Zipcode);
                    parameters.Add("@Country", model.Country);
                    parameters.Add("@PhoneNumber", model.PhoneNumber);
                    parameters.Add("@MobileNo", model.MobileNo);
                    parameters.Add("@Email", model.Email);
                    parameters.Add("@ModifiedBy", userId);

                    _sqlHelper.ExecuteSP("USP_InsertOrUpdateSupplier", parameters);

                    TempData["SuccessMessage"] = "Supplier saved successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error saving supplier data.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult ToggleActive(int id, bool isActive)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@SupplierID", id);
            parameters.Add("@IsActive", !isActive); // toggle
            parameters.Add("@ModifiedBy", userId);

            _sqlHelper.ExecuteSP("USP_Active_InActive_Supplier", parameters);

            // Return new status to JS
            return Json(new { success = true, newStatus = !isActive });
        }
    }
}
