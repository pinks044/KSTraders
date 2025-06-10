using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.Invoice
{
    public class InvoiceItemModel
    {
        public int InvoiceId { get; set; }     // FK to Invoice
        public int SrNo { get; set; }          // Sequential per invoice

        [Required]
        public string GoodsDescription { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "UnitID is required.")]
        public int? UnitID { get; set; }

        [Required]
        [Display(Name = "Per Unit Price")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "Amount")]
        public decimal Subtotal => Quantity * UnitPrice;

        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }


        public int UnitId { get; set; }   // This is needed for mapping unit
        public string? UnitName { get; set; } // To store readable unit name for PDF
    }
}
