using KSTraders.Models.Invoice;
using KSTraders.Services.Pdf;
using QuestPDF.Fluent;  // Required for GeneratePdf() extension

public class PdfService : IPdfService
{
    public byte[] GenerateInvoicePdf(InvoiceModel invoice)
    {
        var document = new InvoiceDocument(invoice);
        return document.GeneratePdf(); // Works because of the using above
    }
}
