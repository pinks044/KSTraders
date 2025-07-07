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

        [HttpGet]
        public IActionResult GetTransports(bool isActive)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@IsActive", isActive);

            var transports = _sqlHelper.QuerySP<TransportConfigModel>("USP_Transport_GetByStatus", parameters).ToList();

            return Json(transports);
        }


        [HttpGet]
        public IActionResult LoadTransportForm()
        {
            return PartialView("_TransportConfigAdd"); // or specify full path if needed
        }

        [HttpPost]
        public IActionResult UpdateTransportStatus([FromBody] TransportStatusRequest request)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            var parameters = new DynamicParameters();
            parameters.Add("@TransportID", request.TransportId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@LoggedInUserId", userId);

            var result = _sqlHelper.QuerySingleOrDefault<int>("USP_Transport_ActiveInActive", parameters);

            if (result == 1)
                return Json(new { success = true, message = "Transport status updated." });
            else
                return Json(new { success = false, message = "Failed to update transport status." });
        }


        [HttpGet]
        public IActionResult GetTransportById(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@TransportID", id);

            var transport = _sqlHelper.QuerySingleOrDefault<TransportConfigModel>("USP_Transport_GetById", parameters);
            if (transport != null)
                return Json(transport);
            else
                return NotFound();
        }

        [HttpPost]
        public IActionResult SaveTransport([FromBody] TransportConfigModel model)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                var parameters = new DynamicParameters();
                parameters.Add("@TransportID", model.TransportId);
                parameters.Add("@TransportName", model.TransportName);
                parameters.Add("@ContactPerson", model.ContactPerson);
                parameters.Add("@MobileNumber", model.MobileNumber);
                parameters.Add("@Email", model.Email);
                parameters.Add("@AddressLine1", model.AddressLine1);
                parameters.Add("@AddressLine2", model.AddressLine2);
                parameters.Add("@City", model.City);
                parameters.Add("@State", model.State);
                parameters.Add("@Pincode", model.Pincode);
                parameters.Add("@Country", model.Country);
                parameters.Add("@LoggedInUserId", userId);

                var result = _sqlHelper.QuerySingleOrDefault<dynamic>("USP_Transport_InsertUpdate", parameters);
                int status = result?.Status ?? 0;

                if (status == 1)
                    return Json(new { success = true, message = "Transport saved successfully." });
                else if (status == 2)
                    return Json(new { success = false, message = "Transport with the same name exists but is inactive." });
                else if (status == 3)
                    return Json(new { success = false, message = "Transport with the same name already exists." });
                else
                    return Json(new { success = false, message = "Failed to save transport." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving transport.");
                return Json(new { success = false, message = "Error saving transport." });
            }
        }

        [HttpPost]
        public IActionResult UpdateTransportDisplayOrder(int transportId, int oldSeq, int newSeq)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                var parameters = new DynamicParameters();
                parameters.Add("@TransportId", transportId);
                parameters.Add("@OldSeq", oldSeq);
                parameters.Add("@NewSeq", newSeq);
                parameters.Add("@ModifiedBy", userId);

                var result = _sqlHelper.ExecuteScalar<int>("USP_Transport_ChangeDisplayOrder", parameters);

                if (result == 1)
                {
                    return Json(new { success = true, message = "Transport order updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update transport order." });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while updating transport order.",
                    error = ex.Message
                });
            }
        }

    }
}
