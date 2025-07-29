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
            _unitService = unitService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var unitList = _unitService.GetAllUnits();
            var model = new PurchaseEntryViewModel
            {
                PurchaseMaster = new PurchaseMasterModel
                {
                    PurchaseDate = DateTime.Today
                },
                PurchaseDetails = new List<PurchaseItemModel>
                {
                    new PurchaseItemModel()
                }, 
                UnitList = unitList 
            };

            return View("Create", model);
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
        public IActionResult Create(PurchaseEntryViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.UnitList = _unitService.GetAllUnits() ?? new List<UnitModel>();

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

                model.UnitList = _unitService.GetAllUnits();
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
