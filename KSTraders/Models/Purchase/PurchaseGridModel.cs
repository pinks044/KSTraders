namespace KSTraders.Models.Purchase
{
    public class PurchaseGridModel
    {
        public int PurchaseID { get; set; }
        public string BillNo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? GrandTotal { get; set; }
        public int? PaymentStatusID { get; set; }
        public string? PaymentStatusName { get; set; }
        public bool IsActive { get; set; }
    }

    public class PurchaseIndexViewModel
    {
        public List<PurchaseGridModel> Purchases { get; set; } = new();
        public List<LookupModel> SupplierList { get; set; } = new();
        public List<LookupModel> PaymentStatusList { get; set; } = new();
    }
}
