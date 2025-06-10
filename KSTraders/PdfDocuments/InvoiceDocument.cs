using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using KSTraders.Models.Invoice;
using System;
using System.Globalization;
using System.Linq;
using KSTraders.Helpers;

namespace KSTraders.Services.Pdf
{
    public class InvoiceDocument : IDocument
    {
        private readonly InvoiceModel _invoice;
        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public InvoiceDocument(InvoiceModel invoice)
        {
            _invoice = invoice;
        }

        private string FormatIndianNumber(decimal amount)
        {
            var culture = new CultureInfo("en-IN");
            var formatted = amount.ToString("N2", culture);
            return amount < 0 ? $"({formatted.TrimStart('-')})" : formatted;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Black));

                // Header
                page.Header().Row(row =>
                {
                    // Define the logo path from wwwroot
                    var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "logo.png");

                    // Use this in your QuestPDF row (check if logo exists to avoid errors)
                    if (File.Exists(logoPath))
                    {
                        row.ConstantColumn(100).Height(80).Image(logoPath);
                    }
                    else
                    {
                        // Optional: if no logo, you can leave the space empty or add fallback text
                        row.ConstantColumn(100).Height(80).Text("");
                    }

                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("KS TRADERS")
                            .FontSize(22).Bold().FontColor(Colors.Black); // Canva blue shade

                        col.Item().Text("Shop No. – 48, Shiv Sai Residency, Vakaneda, Chalthan,\nTa. Palsana, Dist. Surat, Pincode - 394 305")
                            .FontSize(9).FontColor(Colors.Grey.Darken2);
                        col.Item().Text("Mob.: 98252 11527 | E-mail: suhaspatel1527@gmail.com")
                            .FontSize(9).FontColor(Colors.Grey.Darken2);
                        col.Item().Text("GSTIN: 24AAWFK9684N1Z3").FontSize(9).FontColor(Colors.Grey.Darken2);
                    });

                    row.ConstantColumn(180).Column(col =>
                    {
                        col.Item().AlignRight().Text("TAX INVOICE").FontSize(20).Bold().FontColor(Colors.Blue.Darken4);
                        col.Item().AlignRight().Text($"Invoice No: {_invoice.InvoiceId}").FontSize(10);
                        col.Item().AlignRight().Text($"Date: {_invoice.InvoiceDate:dd-MMM-yyyy}").FontSize(10);
                    });
                });

                // Buyer and PO Details
                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        // Bill To Box
                        row.RelativeColumn().Background(Colors.Grey.Lighten5).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                        {
                            c.Item().Text("Bill To:").FontSize(12).Bold();
                            c.Item().Text(_invoice.BuyerName).FontSize(11);
                            c.Item().Text($"Address: {_invoice.BuyerAddress ?? "-"}").FontSize(10);
                            c.Item().Text($"GSTIN: {_invoice.BuyerGSTNumber ?? "-"}").FontSize(10);
                            c.Item().Text($"Mobile: {_invoice.BuyerMobileNumber}").FontSize(10);
                        });

                        // PO Details Box
                        row.ConstantColumn(150).Background(Colors.Grey.Lighten5).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(po =>
                        {
                            po.Item().Text("Purchase Order").FontSize(12).Bold();
                            po.Item().Text($"PO No: {_invoice.PurchaseOrderNumber ?? "-"}").FontSize(10);
                            po.Item().Text($"PO Date: {_invoice.PurchaseOrderDate?.ToString("dd-MMM-yyyy") ?? "-"}").FontSize(10);
                        });
                    });


                    // Invoice Table
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(5);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Description");
                            header.Cell().Element(CellStyle).AlignCenter().Text("Qty");
                            header.Cell().Element(CellStyle).AlignCenter().Text("Unit");
                            header.Cell().Element(CellStyle).AlignRight().Text("Rate (₹)");
                            header.Cell().Element(CellStyle).AlignRight().Text("Subtotal (₹)");
                        });

                        IContainer CellStyle(IContainer container) => container
                            .Background(Colors.White)
                            .PaddingVertical(5)
                            .PaddingHorizontal(7)
                            .BorderBottom(1)
                            .BorderColor(Colors.Black);

                        bool isEven = false;
                        foreach (var item in _invoice.InvoiceItems)
                        {
                            var bg = isEven ? Colors.White : Colors.Grey.Lighten4;
                            isEven = !isEven;

                            table.Cell().Background(bg).Padding(5).Text(item.GoodsDescription ?? "");
                            table.Cell().Background(bg).AlignCenter().Padding(5).Text(item.Quantity.ToString());
                            table.Cell().Background(bg).AlignCenter().Padding(5).Text(item.UnitName ?? "-");
                            table.Cell().Background(bg).AlignRight().Padding(5).Text(FormatIndianNumber(item.UnitPrice));
                            table.Cell().Background(bg).AlignRight().Padding(5).Text(FormatIndianNumber(item.Subtotal));
                        }

                    });

                    // payment & Summary
                    col.Item().PaddingTop(30).Row(row =>
                    {
                        // Payment Details
                        row.ConstantColumn(200).Column(gstBank =>
                        {
                            gstBank.Item().PaddingBottom(5).Text("PAYMENT INFORMATION")
                            .FontSize(11).SemiBold().FontColor(Colors.Black);

                            gstBank.Item().PaddingBottom(2).Row(row =>
                            {
                                row.RelativeColumn().Text("GSTIN:").FontSize(10);
                                row.RelativeColumn().Text("24AAWFK9684N1Z3").FontSize(10);
                            });

                            gstBank.Item().PaddingBottom(2).Row(row =>
                            {
                                row.RelativeColumn().Text("PAN No:").FontSize(10);
                                row.RelativeColumn().Text("AAWFK9684N").FontSize(10);
                            });

                            gstBank.Item().PaddingBottom(2).Row(row =>
                            {
                                row.RelativeColumn().Text("Bank Name:").FontSize(10);
                                row.RelativeColumn().Text("ICICI BANK").FontSize(10);
                            });

                            gstBank.Item().PaddingBottom(2).Row(row =>
                            {
                                row.RelativeColumn().Text("A/C No:").FontSize(10);
                                row.RelativeColumn().Text("347805500482").FontSize(10);
                            });

                            gstBank.Item().PaddingBottom(2).Row(row =>
                            {
                                row.RelativeColumn().Text("Branch Name:").FontSize(10);
                                row.RelativeColumn().Text("KADODARA").FontSize(10);
                            });

                            gstBank.Item().Row(row =>
                            {
                                row.RelativeColumn().Text("IFSC Code:").FontSize(10);
                                row.RelativeColumn().Text("ICICI0003478").FontSize(10);
                            });

                        });

                        // Summary
                        row.RelativeColumn().AlignRight().Column(summary =>
                        {
                            void AddRow(string label, decimal val, bool bold = false)
                            {
                                summary.Item().Row(r =>
                                {
                                    r.ConstantColumn(120).Text(label).FontSize(12);
                                    r.ConstantColumn(80).AlignRight().Text(FormatIndianNumber(val)).FontSize(12).SemiBold();
                                });
                            }

                            AddRow("Total Amount:", _invoice.TotalAmount);
                            AddRow("Freight Charges:", _invoice.FreightCharges);
                            AddRow("Taxable Amount:", _invoice.TaxableValue);
                            AddRow($"CGST ({_invoice.CGSTPercent} %):", _invoice.CGSTAmount);
                            AddRow($"SGST ({_invoice.SGSTPercent} %):", _invoice.SGSTAmount);
                            AddRow($"IGST ({_invoice.IGSTPercent} %):", _invoice.IGSTAmount);
                            AddRow("Round Off:", _invoice.SquareOffAmount);

                            summary.Item().PaddingVertical(2).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                            AddRow("Grand Total:", _invoice.GrandTotal, true);
                        });

                    });

                    col.Item().PaddingTop(8).AlignRight().Text($"Amount in Words: {IndianNumberToWordsConverter.ConvertAmountToWords(_invoice.GrandTotal)}")
                        .Italic().FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                // Footer
                page.Footer().PaddingTop(10).Row(row =>
                {
                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("Terms & Conditions").Bold().FontSize(10);
                        col.Item().Text("1. Payment within 15 days.\n2. Delivery within 30 days.").FontSize(9);
                    });

                    row.ConstantColumn(200).Column(col =>
                    {
                        col.Item().AlignRight().Text("For KS Traders").Bold().FontSize(12);
                        col.Item().PaddingTop(30).AlignRight().Text("Authorised Signatory").FontSize(10);
                    });
                });

            });
        }
    }
}
