using Dapper;
using KSTraders.Models;
using KSTraders.Models.Buyer;
using KSTraders.Models.Invoice;
using KSTraders.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using KSTraders.Services.Pdf;



namespace KSTraders.Controllers
{
    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly ISqlHelper _sqlHelper;
        private readonly IAntiforgery _antiforgery;
        private readonly IUnitService _unitService;
        private readonly ILogger<InvoiceController> _logger;
        private readonly IPdfService _pdfService;



        public InvoiceController(ILogger<InvoiceController> logger,IUnitService unitService,ISqlHelper sqlHelper,IAntiforgery antiforgery, IPdfService pdfService)
        {
            _logger = logger;
            _unitService = unitService;
            _sqlHelper = sqlHelper;
            _antiforgery = antiforgery;
            _pdfService = pdfService;
        }
        public IActionResult InvoiceIndex()
        {
            var filter = new InvoiceFilterViewModel(); // no filter initially
            filter.Invoice = GetFilteredInvoices(filter);
            return View(filter); // pass to strongly typed view
        }

        [HttpGet]
        public IActionResult Index(InvoiceFilterViewModel filter)
        {
            filter.Invoice = GetFilteredInvoices(filter);
            return View("InvoiceIndex", filter);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new InvoiceModel
            {
                InvoiceDate = DateTime.Today,
                UnitList = _unitService.GetAllUnits() ?? new List<UnitModel>(),
                InvoiceItems = new List<InvoiceItemModel> { new InvoiceItemModel() }
            };
            return View("CreateOrEdit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InvoiceModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.UnitList = _unitService.GetAllUnits() ?? new List<UnitModel>();

                    // Log the validation errors
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    string errorMessages = string.Join("; ", errors);

                    _logger.LogWarning("Model validation failed: {Errors}", errorMessages);

                    // Refill UnitList so the dropdown is not empty on validation error
                    return View("CreateOrEdit", model);
                }

                int? userId = HttpContext.Session.GetInt32("UserId");

                // Convert invoice summary and items to XML
                var invoiceSummaryXml = ConvertInvoiceSummaryToXml(model);
                var invoiceItemsXml = ConvertInvoiceItemsToXml(model.InvoiceItems);

                // Prepare parameters for stored procedure
                var param = new DynamicParameters();
                param.Add("@InvoiceId", model.InvoiceId);
                param.Add("@InvoiceDate", model.InvoiceDate);
                param.Add("@InvoiceSummaryXML", invoiceSummaryXml, DbType.Xml);
                param.Add("@ModifiedBy", userId);
                param.Add("@InvoiceDetailsXML", invoiceItemsXml, DbType.Xml);

                // Execute SP to insert or update invoice
                _sqlHelper.ExecuteSP("USP_InsertOrUpdateInvoice", param);

                TempData["SuccessMessage"] = "Invoice saved successfully.";
                return RedirectToAction(nameof(InvoiceIndex));
            }
            catch (Exception ex)
            {
                // Log detailed error
                _logger.LogError(ex, "Error occurred while creating invoice. InvoiceId: {InvoiceId}, UserId: {UserId}", model.InvoiceId, HttpContext.Session.GetInt32("UserId"));

                model.UnitList = _unitService.GetAllUnits();

                // Display user-friendly error
                ModelState.AddModelError("", "An unexpected error occurred while saving the invoice.");

                return View("CreateOrEdit", model);
            }
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var param = new DynamicParameters();
            param.Add("@InvoiceId", id);

            using var multi = _sqlHelper.QueryMultipleSP("USP_GetInvoiceById", param);
            var invoice = multi.ReadSingleOrDefault<InvoiceModel>();

            if (invoice == null)
                return NotFound();

            invoice.InvoiceItems = multi.Read<InvoiceItemModel>().ToList();

            var unitList = _unitService.GetAllUnits();
            invoice.UnitList = unitList; 

            foreach (var item in invoice.InvoiceItems)
            {
                if (item.UnitId.HasValue)
                {
                    item.UnitName = unitList.FirstOrDefault(u => u.UnitID == item.UnitId.Value)?.Unit;
                }
            }


            return View("CreateOrEdit", invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(InvoiceModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Units = _unitService.GetAllUnits();
                return View("CreateOrEdit", model);
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            var invoiceItemsXml = ConvertInvoiceItemsToXml(model.InvoiceItems);
            var invoiceSummaryXml = ConvertInvoiceSummaryToXml(model);

            var param = new DynamicParameters();
            param.Add("@InvoiceId", model.InvoiceId);
            param.Add("@InvoiceDate", model.InvoiceDate);
            param.Add("@InvoiceSummaryXML", invoiceSummaryXml, DbType.Xml);
            param.Add("@ModifiedBy", userId);
            param.Add("@InvoiceDetailsXML", invoiceItemsXml, DbType.Xml);

            _sqlHelper.ExecuteSP("USP_InsertOrUpdateInvoice", param);

            TempData["SuccessMessage"] = "Invoice updated successfully.";
            return RedirectToAction(nameof(InvoiceIndex));
        }



        [HttpGet]
        public IActionResult GetAntiforgeryToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            return Json(new { token = tokens.RequestToken });
        }

        [HttpGet]
        public IActionResult SearchBuyer(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return Json(Enumerable.Empty<BuyerLookupModel>());

            var parameters = new DynamicParameters();
            parameters.Add("@SearchTerm", searchTerm);

            var buyers = _sqlHelper.QuerySP<BuyerLookupModel>("USP_GetBuyerBySearchTerm", parameters).ToList();

            return Json(buyers);
        }
        private string ConvertInvoiceSummaryToXml(InvoiceModel model)
        {
            var doc = new XDocument(
                new XElement("InvoiceSummary",
                    new XElement("BuyerDetails",
                        new XElement("BuyerId", model.BuyerId),
                        new XElement("BuyerName", model.BuyerName),
                        new XElement("BuyerFullAddress", model.BuyerAddress),
                        new XElement("BuyerMobileNumber", model.BuyerMobileNumber),
                        new XElement("BuyerGSTNumber", model.BuyerGSTNumber),
                        new XElement("PurchaseOrderNumber", model.PurchaseOrderNumber),
                        new XElement("PurchaseOrderDate", model.PurchaseOrderDate?.ToString("yyyy-MM-dd"))
                    ),
                    new XElement("GSTDetails",
                        new XElement("CGSTPercent", model.CGSTPercent ?? 0),
                        new XElement("CGSTAmount", model.CGSTAmount),
                        new XElement("SGSTPercent", model.SGSTPercent ?? 0),
                        new XElement("SGSTAmount", model.SGSTAmount),
                        new XElement("IGSTPercent", model.IGSTPercent ?? 0),
                        new XElement("IGSTAmount", model.IGSTAmount)
                    ),
                    new XElement("Totals",
                        new XElement("TotalAmount", model.TotalAmount),
                        new XElement("FreightCharges", model.FreightCharges),
                        new XElement("TaxableValue", model.TaxableValue),
                        new XElement("CalculatedTotal", model.CalculatedTotal),
                        new XElement("SquareOffAmount", model.SquareOffAmount),
                        new XElement("GrandTotal", model.GrandTotal)
                    )
                )
            );

            return doc.ToString();
        }

        private string ConvertInvoiceItemsToXml(List<InvoiceItemModel> items)
        {
            var xmlDoc = new System.Xml.Linq.XDocument(
                new System.Xml.Linq.XElement("InvoiceItems",
                    items.Select(item =>
                        new System.Xml.Linq.XElement("InvoiceItem",
                            new System.Xml.Linq.XElement("SrNo", items.IndexOf(item) + 1),
                            new System.Xml.Linq.XElement("GoodsDescription", item.GoodsDescription ?? ""),
                            new System.Xml.Linq.XElement("Quantity", item.Quantity),
                            new System.Xml.Linq.XElement("UnitID", item.UnitId),
                            new System.Xml.Linq.XElement("UnitPrice", item.UnitPrice),
                            new System.Xml.Linq.XElement("Amount", item.Quantity * item.UnitPrice)
                        )
                    )
                )
            );

            return xmlDoc.ToString();
        }

        [HttpGet]
        private List<InvoiceGridModel> GetFilteredInvoices(InvoiceFilterViewModel filter)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@InvoiceFromDate", filter.InvoiceFromDate?.Date);
            parameters.Add("@InvoiceToDate", filter.InvoiceToDate?.Date);
            parameters.Add("@BuyerName", string.IsNullOrWhiteSpace(filter.BuyerName) ? null : filter.BuyerName.Trim());
            parameters.Add("@BuyerGSTNumber", string.IsNullOrWhiteSpace(filter.BuyerGSTNumber) ? null : filter.BuyerGSTNumber.Trim());
            parameters.Add("@PONumber", string.IsNullOrWhiteSpace(filter.PONumber) ? null : filter.PONumber.Trim());
            parameters.Add("@POFromDate", filter.POFromDate?.Date);
            parameters.Add("@POToDate", filter.POToDate?.Date);
            parameters.Add("@IsActive", filter.IsActive); // <-- Add this line
            return _sqlHelper.QuerySP<InvoiceGridModel>("usp_InvoiceMaster_GetFiltered", parameters).ToList();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id, bool isActive)
        {
            Console.WriteLine("Toggle called"); // For Console Apps
            _logger.LogInformation($"Toggle called: ID={id}, IsActive={isActive}");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var param = new DynamicParameters();
            param.Add("@InvoiceID", id);
            param.Add("@IsActive", !isActive); // Toggle the status
            param.Add("@ModifiedBy", userId);

            _sqlHelper.ExecuteSP("USP_ActiveInActiveInvoice", param);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, newStatus = !isActive });
            }

            return RedirectToAction(nameof(InvoiceIndex));
        }

        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {

            var param = new DynamicParameters();
            param.Add("@InvoiceId", id);

            using var multi = _sqlHelper.QueryMultipleSP("USP_GetInvoiceById", param);
            var invoice = multi.ReadSingleOrDefault<InvoiceModel>();

            if (invoice == null)
                return NotFound();

            invoice.InvoiceItems = multi.Read<InvoiceItemModel>().ToList();

            // Get unit list once
            var unitList = _unitService.GetAllUnits();

            // Map UnitName for each item based on UnitId
            foreach (var item in invoice.InvoiceItems)
            {
                item.UnitName = unitList.FirstOrDefault(u => u.UnitID == item.UnitId)?.Unit;
            }


            var pdfBytes = _pdfService.GenerateInvoicePdf(invoice);
            return File(pdfBytes, "application/pdf", $"Invoice_{id}.pdf");
        }

        private InvoiceModel GetInvoiceByIdFromDb(int id)
        {
            var param = new DynamicParameters();
            param.Add("@InvoiceId", id);

            using var multi = _sqlHelper.QueryMultipleSP("USP_GetInvoiceById", param);
            var invoice = multi.ReadSingleOrDefault<InvoiceModel>();

            if (invoice != null)
                invoice.InvoiceItems = multi.Read<InvoiceItemModel>().ToList();

            return invoice;
        }
    }
}
