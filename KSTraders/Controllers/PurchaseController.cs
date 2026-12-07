using Dapper;
using KSTraders.Models;
using KSTraders.Models.Purchase;
using KSTraders.Services;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Xml.Linq;

namespace KSTraders.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly ILogger<PurchaseController> _logger;
        private readonly IUnitService _unitService;

        public PurchaseController(ILogger<PurchaseController> logger, ISqlHelper sqlHelper, IUnitService unitService)
        {
            _logger = logger;
            _sqlHelper = sqlHelper;
            _unitService = unitService;
        }

        public IActionResult Index()
        {
            var model = new PurchaseIndexViewModel();

            try
            {
                using (var multi = _sqlHelper.ExecuteProcedureWithMultipleResults("USP_Purchase_PageLoad", new { }))
                {
                    model.SupplierList = multi.Read<LookupModel>().ToList();
                    multi.Read<LookupModel>(); // transport
                    multi.Read<LookupModel>(); // received by
                    multi.Read<LookupModel>(); // payment by
                    multi.Read<LookupModel>(); // payment made by
                    model.PaymentStatusList = multi.Read<LookupModel>().ToList();
                }

                model.Purchases = QueryPurchases(null, null, null, null, null, "true");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading purchase list.");
                TempData["ErrorMessage"] = "Failed to load purchases.";
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult FilterPurchase(string? billNo, int? supplierId, int? paymentStatusId, DateTime? fromDate, DateTime? toDate, string? isActive)
        {
            try
            {
                var purchases = QueryPurchases(billNo, supplierId, paymentStatusId, fromDate, toDate, isActive);
                return PartialView("_PurchaseGridPartial", purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering purchases.");
                return StatusCode(500, "Failed to load purchases.");
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new PurchaseEntryViewModel
            {
                PurchaseMaster = new PurchaseMasterModel
                {
                    PurchaseDate = DateTime.Today
                }
            };
            PopulateLookups(model);

            return View("Create", model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var purchase = GetPurchase(id);
            if (purchase == null)
            {
                return NotFound();
            }

            var model = new PurchaseEntryViewModel
            {
                PurchaseMaster = purchase.PurchaseMaster,
                PurchaseDetails = purchase.PurchaseDetails
            };
            PopulateLookups(model);

            return View("Create", model);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var purchase = GetPurchase(id);
            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }

        [HttpPost]
        public IActionResult ToggleActive(int id, bool isActive)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@PurchaseID", id);
                parameters.Add("@IsActive", !isActive);
                parameters.Add("@ModifiedBy", HttpContext.Session.GetInt32("UserId"));

                _sqlHelper.ExecuteSP("USP_Purchase_ActiveInActive", parameters);

                return Json(new { success = true, newStatus = !isActive });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling purchase status. PurchaseID: {PurchaseID}", id);
                return Json(new { success = false, message = "Failed to update purchase status." });
            }
        }

        private void PopulateLookups(PurchaseEntryViewModel model)
        {
            model.UnitList = _unitService.GetAllUnits() ?? new List<UnitModel>();

            using var multi = _sqlHelper.ExecuteProcedureWithMultipleResults("USP_Purchase_PageLoad", new { });
            model.SupplierList = multi.Read<LookupModel>().ToList();
            model.TransportList = multi.Read<LookupModel>().ToList();
            model.TransportReceivedByList = multi.Read<LookupModel>().ToList();
            model.TransportPaymentByList = multi.Read<LookupModel>().ToList();
            model.PaymentMadeByList = multi.Read<LookupModel>().ToList();
            model.PaymentStatusList = multi.Read<LookupModel>().ToList();
        }

        private List<PurchaseGridModel> QueryPurchases(string? billNo, int? supplierId, int? paymentStatusId, DateTime? fromDate, DateTime? toDate, string? isActive)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@BillNo", string.IsNullOrWhiteSpace(billNo) ? null : billNo.Trim());
            parameters.Add("@SupplierID", supplierId);
            parameters.Add("@PaymentStatusID", paymentStatusId);
            parameters.Add("@FromDate", fromDate?.Date, DbType.Date);
            parameters.Add("@ToDate", toDate?.Date, DbType.Date);
            parameters.Add("@IsActive", bool.TryParse(isActive, out var active) ? active : (bool?)null);

            return _sqlHelper.QuerySP<PurchaseGridModel>("USP_Purchase_GetFiltered", parameters).ToList();
        }

        private PurchaseViewModel? GetPurchase(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PurchaseID", id);

            using var multi = _sqlHelper.QueryMultipleSP("USP_Purchase_GetById", parameters);
            var master = multi.ReadSingleOrDefault<PurchaseMasterModel>();
            if (master == null)
            {
                return null;
            }

            return new PurchaseViewModel
            {
                PurchaseMaster = master,
                PurchaseDetails = multi.Read<PurchaseItemModel>().ToList()
            };
        }

        [HttpGet]
        public IActionResult LoadPurchaseDropdowns()
        {
            try
            {
                var supplierList = new List<LookupModel>();

                var transportList = new List<LookupModel>();
                var transportReceivedByList = new List<LookupModel>();
                var transportPaymentByList = new List<LookupModel>();

                var paymentMadeByList = new List<LookupModel>();
                var paymentStatusList = new List<LookupModel>();

                using (var multi = _sqlHelper.ExecuteProcedureWithMultipleResults("USP_Purchase_PageLoad", new { }))
                {
                    supplierList = multi.Read<LookupModel>().ToList();

                    transportList = multi.Read<LookupModel>().ToList();
                    transportReceivedByList = multi.Read<LookupModel>().ToList();
                    transportPaymentByList = multi.Read<LookupModel>().ToList();
                   
                    paymentMadeByList = multi.Read<LookupModel>().ToList();
                    paymentStatusList = multi.Read<LookupModel>().ToList();
                }

                var result = new
                {
                    supplierList,
                    transportList,
                    transportReceivedByList,
                    transportPaymentByList,
                    paymentMadeByList,
                    paymentStatusList
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dropdowns for purchase entry.");
                return StatusCode(500, "Failed to load dropdown data.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PurchaseEntryViewModel model) => Create(model);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PurchaseEntryViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    PopulateLookups(model);

                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    string errorMessages = string.Join("; ", errors);
                    _logger.LogWarning("Purchase model validation failed: {Errors}", errorMessages);

                    return View("Create", model);
                }

                int? userId = HttpContext.Session.GetInt32("UserId");

                // Convert summary & details to XML
                string purchaseSummaryXml = ConvertPurchaseSummaryToXml(model.PurchaseMaster);
                string purchaseItemsXml = ConvertPurchaseItemsToXml(model.PurchaseDetails);

                var param = new DynamicParameters();
                param.Add("@PurchaseId", model.PurchaseMaster.PurchaseID);
                param.Add("@PurchaseDate", model.PurchaseMaster.PurchaseDate);
                param.Add("@PurchaseSummaryXML", purchaseSummaryXml, DbType.Xml);
                param.Add("@PurchaseItemsXML", purchaseItemsXml, DbType.Xml);
                param.Add("@ModifiedBy", userId);

                _sqlHelper.ExecuteSP("USP_InsertOrUpdatePurchase", param);

                TempData["SuccessMessage"] = "Purchase saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving purchase. PurchaseID: {PurchaseID}, UserId: {UserId}", model.PurchaseMaster?.PurchaseID, HttpContext.Session.GetInt32("UserId"));

                PopulateLookups(model);
                ModelState.AddModelError("", "An unexpected error occurred while saving the purchase.");
                return View("Create", model);
            }
        }
        private string ConvertPurchaseSummaryToXml(PurchaseMasterModel model)
        {
            var doc = new XDocument(
                new XElement("PurchaseSummary",
                    new XElement("BillNo", model.BillNo),
                    new XElement("PurchaseDate", model.PurchaseDate.ToString("yyyy-MM-dd")),
                    new XElement("SupplierID", model.SupplierID),
                    new XElement("SupplierContactPerson", model.SupplierContactPerson ?? string.Empty),
                    new XElement("BillAmount", model.BillAmount),
                    new XElement("CGST", model.CGST ?? 0),
                    new XElement("SGST", model.SGST ?? 0),
                    new XElement("IGST", model.IGST ?? 0),
                    new XElement("CGST_Amount", model.CGST_Amount ?? 0),
                    new XElement("SGST_Amount", model.SGST_Amount ?? 0),
                    new XElement("IGST_Amount", model.IGST_Amount ?? 0),
                    new XElement("Discount", model.Discount ?? 0),
                    new XElement("TotalAmount", model.TotalAmount ?? 0),
                    new XElement("TransportID", model.TransportID ?? 0),
                    new XElement("TransportReceivedByID", model.TransportReceivedByID ?? 0),
                    new XElement("TransportPaymentByID", model.TransportPaymentByID ?? 0),
                    new XElement("TransportPayment", model.TransportPayment ?? 0),
                    new XElement("OtherCharges", model.OtherCharges ?? 0),
                    new XElement("GrandTotal", model.GrandTotal ?? 0),
                    new XElement("PaymentStatusID", model.PaymentStatusID ?? 0),
                    new XElement("PaymentMadeByID", model.PaymentMadeByID ?? 0),
                    new XElement("Remarks", model.Remarks ?? string.Empty)
                )
            );

            return doc.ToString(SaveOptions.DisableFormatting);
        }
        private string ConvertPurchaseItemsToXml(List<PurchaseItemModel> items)
        {
            var doc = new XDocument(
                new XElement("PurchaseItems",
                    items.Select(item =>
                        new XElement("PurchaseItem",
                            new XElement("SrNo", item.SrNo),
                            new XElement("GoodsDescription", item.GoodsDescription ?? string.Empty),
                            new XElement("Quantity", item.Quantity),
                            new XElement("UnitID", item.UnitId),
                            new XElement("UnitPrice", item.UnitPrice),
                            new XElement("Amount", item.Subtotal),
                            new XElement("IsStockAvailable", item.IsStockAvailable)
                        )
                    )
                )
            );

            return doc.ToString(SaveOptions.DisableFormatting);
        }

    }
}
