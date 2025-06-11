using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace KSTraders.Models.Invoice
{
    public class InvoiceModel
    {
        [Key]
        public int InvoiceId { get; set; }

        [Required]
        [Display(Name = "Invoice Date")]
        public DateTime InvoiceDate { get; set; }

        public int BuyerId { get; set; } // Foreign key reference

        // Snapshot fields
        [Required]
        public string BuyerName { get; set; }

        public string? BuyerAddress { get; set; }
        
        [StringLength(50)]
        [Display(Name = "GST Number")]
        public string? BuyerGSTNumber { get; set; }

        [StringLength(20)]
        [Display(Name = "Mobile Number")]
        public string? BuyerMobileNumber { get; set; }

        [Display(Name = "PO Number")]
        public string? PurchaseOrderNumber { get; set; }

        [Display(Name = "PO Date")]
        public DateTime? PurchaseOrderDate { get; set; }
        
        [DefaultValue(0)]
        public decimal FreightCharges { get; set; }

        [Display(Name = "CGST %")]
        [DefaultValue(0)]
        public decimal? CGSTPercent { get; set; }
        
        [Display(Name = "SGST %")]
        [DefaultValue(0)]
        public decimal? SGSTPercent { get; set; }
        
        [Display(Name = "IGST %")]
        [DefaultValue(0)]
        public decimal? IGSTPercent { get; set; }

        public List<UnitModel> UnitList { get; set; } = new List<UnitModel>();

        // Item details
        public List<InvoiceItemModel> InvoiceItems { get; set; } = new List<InvoiceItemModel>();

        // Computed values
        [Display(Name = "Taxable Value")]
        public decimal TotalAmount => InvoiceItems.Sum(item => item.Subtotal);

        public decimal TaxableValue => TotalAmount + FreightCharges;

        public decimal CGSTAmount => CGSTPercent.HasValue ? TaxableValue * CGSTPercent.Value / 100 : 0;
        public decimal SGSTAmount => SGSTPercent.HasValue ? TaxableValue * SGSTPercent.Value / 100 : 0;
        public decimal IGSTAmount => IGSTPercent.HasValue ? TaxableValue * IGSTPercent.Value / 100 : 0;

        // This is the total before rounding
        public decimal CalculatedTotal => TaxableValue + CGSTAmount + SGSTAmount + IGSTAmount;

        public decimal SquareOffAmount
        {
            get
            {
                var roundedTotal = Math.Round(CalculatedTotal, 0, MidpointRounding.AwayFromZero);
                return roundedTotal - CalculatedTotal;
            }
        }
        [Display(Name = "Grand Total")]
        public decimal GrandTotal => Math.Round(CalculatedTotal, 0, MidpointRounding.AwayFromZero);

        // Auditing & status
        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

}
