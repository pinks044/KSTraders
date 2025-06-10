using KSTraders.Models;
using KSTraders.Models.Invoice;

public interface IPdfService
{
    byte[] GenerateInvoicePdf(InvoiceModel invoice);
}
