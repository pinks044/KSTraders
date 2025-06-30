using Dapper;
using KSTraders.Models;
using KSTraders.Models.Invoice;
using KSTraders.Models.MasterMaintenance;
using Microsoft.AspNetCore.Mvc;

namespace KSTraders.Controllers
{
    public class MasterMaintenanceController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly ILogger<MasterMaintenanceController> _logger;


        public MasterMaintenanceController(ILogger<MasterMaintenanceController> logger, ISqlHelper sqlHelper)
        {
            _logger = logger;
            _sqlHelper = sqlHelper;
        }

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

    }
}
