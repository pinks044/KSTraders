using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.Purchase
{
    public class PurchaseItemModel
    {
        public int PurchaseId { get; set; }
        public int SrNo { get; set; }

        [Required]
        public string GoodsDescription { get; set; }

        public int Quantity { get; set; }

        public int? UnitId { get; set; }   
        public string? UnitName { get; set; }

        [Display(Name = "Rate")]
        public decimal UnitPrice { get; set; }

        public decimal Subtotal => Quantity * UnitPrice;

        public bool? IsStockAvailable { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }


}
