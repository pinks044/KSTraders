namespace KSTraders.Models.Invoice
{
    public class InvoiceFilterViewModel
    {
        public DateTime? InvoiceFromDate { get; set; }
        public DateTime? InvoiceToDate { get; set; }
        public string BuyerName { get; set; }
        public string BuyerGSTNumber { get; set; }
        public string PONumber { get; set; }
        public DateTime? POFromDate { get; set; }
        public DateTime? POToDate { get; set; }
        public bool? IsActive { get; set; }
        public List<InvoiceGridModel> Invoice { get; set; } = new List<InvoiceGridModel>();

    }
}
