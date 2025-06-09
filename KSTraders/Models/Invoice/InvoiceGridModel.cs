namespace KSTraders.Models.Invoice
{
    public class InvoiceGridModel
    {
        public int InvoiceID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string BuyerName { get; set; }
        public string BuyerGSTNumber { get; set; }
        public string PONumber { get; set; }
        public DateTime? PODate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
