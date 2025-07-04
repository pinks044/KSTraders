using Dapper;
using KSTraders.Models.MasterMaintenance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace KSTraders.Controllers
{
    [Authorize]
    public class MasterMaintenanceController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly ILogger<MasterMaintenanceController> _logger;


        public MasterMaintenanceController(ILogger<MasterMaintenanceController> logger, ISqlHelper sqlHelper)
        {
            _logger = logger;
            _sqlHelper = sqlHelper;
        }

        [Authorize]
        public IActionResult Index()
        {
            var model = new MasterMaintenanceConfigModel
            {
                UnitConfig = new UnitConfigModel(),
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult GetUnits(bool isActive)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@IsActive", isActive);

            var units = _sqlHelper.QuerySP<UnitConfigModel>("usp_GetUnitsByStatus", parameters).ToList();

            return Json(units);
        }

        [HttpPost]
        public IActionResult UpdateUnitStatus([FromBody] UnitStatusRequest request)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@UnitID", request.UnitId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@LoggedInUserId", userId);

            var result = _sqlHelper.QuerySingleOrDefault<int>("USP_Unit_ActiveInActive", parameters);

            if (result == 1)
                return Json(new { success = true, message = "Unit status updated." });
            else
                return Json(new { success = false, message = "Failed to update unit status." });
        }

        public IActionResult LoadUnitForm()
        {
            var model = new UnitConfigModel();
            return PartialView("_UnitConfigAdd", model);
        }

        [HttpGet]
        public IActionResult GetUnitById(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UnitID", id);

            var unit = _sqlHelper.QuerySingleOrDefault<UnitConfigModel>("USP_Unit_GetById", parameters);
            if (unit != null)
                return Json(unit);
            else
                return NotFound();
        }

        [HttpPost]
        public IActionResult SaveUnit([FromBody] UnitConfigModel model)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                var parameters = new DynamicParameters();
                parameters.Add("@UnitID", model.UnitId);
                parameters.Add("@UnitName", model.UnitName);
                parameters.Add("@UnitDescription", model.UnitDescription);
                parameters.Add("@LoggedInUserId", userId);

                var result = _sqlHelper.QuerySingleOrDefault<dynamic>("USP_Unit_InsertUpdate", parameters);

                int status = result?.Status ?? 0;

                if (status == 1)
                    return Json(new { success = true, message = "Unit Saved successfully." });
                else if (status == 2)
                    return Json(new { success = false, message = "Unit with the same name already exists but is in inactive list." });
                else if (status == 3)
                    return Json(new { success = false, message = "Unit with the same name already exists." });
                else
                    return Json(new { success = false, message = "Failed to save Unit." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving unit.");
                return Json(new { success = false, message = "Error saving unit." });
            }
        }

        [HttpPost]
        public IActionResult UpdateUnitDisplayOrder(int unitId, int oldSeq, int newSeq)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
               
                var parameters = new DynamicParameters();
                parameters.Add("@UnitId", unitId);
                parameters.Add("@OldSeq", oldSeq);
                parameters.Add("@NewSeq", newSeq);
                parameters.Add("@ModifiedBy", userId);

                var result = _sqlHelper.ExecuteScalar<int>("USP_Unit_ChangeDisplayOrder", parameters);

                if (result == 1)
                {
                    return Json(new { success = true, message = "Unit order updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update unit order." });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while updating unit order.",
                    error = ex.Message
                });
            }
        }

    }
}
