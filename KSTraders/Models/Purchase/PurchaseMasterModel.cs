namespace KSTraders.Models.Purchase
{
    public class PurchaseMasterModel
    {
        public int PurchaseID { get; set; }
        public string BillNo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int SupplierID { get; set; }
        public string? SupplierContactPerson { get; set; }
        public decimal BillAmount { get; set; }
        public decimal? CGST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? IGST { get; set; }
        public decimal? CGST_Amount { get; set; }
        public decimal? SGST_Amount { get; set; }
        public decimal? IGST_Amount { get; set; }
        public decimal? Discount { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? TransportID { get; set; }
        public int? TransportReceivedByID { get; set; }
        public int? TransportPaymentByID { get; set; }
        public decimal? TransportPayment { get; set; }
        public decimal? OtherCharges { get; set; }
        public decimal? GrandTotal { get; set; }
        public int? PaymentStatusID { get; set; }
        public int? PaymentMadeByID { get; set; }
        public string? Remarks { get; set; }
        public string? SupplierName { get; set; }
        public string? TransportName { get; set; }
        public string? TransportReceivedByName { get; set; }
        public string? TransportPaymentByName { get; set; }
        public string? PaymentStatusName { get; set; }
        public string? PaymentMadeByName { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

}
