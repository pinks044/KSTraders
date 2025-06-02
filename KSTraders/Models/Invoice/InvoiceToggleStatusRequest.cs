namespace KSTraders.Models.Invoice
{
    public class InvoiceToggleStatusRequest
    {
        public int InvoiceId { get; set; }
        public bool IsActive { get; set; }
    }
}
