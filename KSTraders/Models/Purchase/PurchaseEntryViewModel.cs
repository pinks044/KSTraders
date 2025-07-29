namespace KSTraders.Models.Purchase
{
    public class PurchaseEntryViewModel
    {
        public PurchaseMasterModel PurchaseMaster { get; set; } = new();

        public List<PurchaseItemModel> PurchaseDetails { get; set; } = new();

        // Dropdowns
        public List<UnitModel> UnitList { get; set; } = new();
        public List<LookupModel> SupplierList { get; set; } = new();
        public List<LookupModel> TransportList { get; set; } = new();
        public List<LookupModel> PaymentStatusList { get; set; } = new();
        public List<LookupModel> TransportReceivedByList { get; set; } = new();
        public List<LookupModel> TransportPaymentByList { get; set; } = new();
        public List<LookupModel> PaymentMadeByList { get; set; } = new();
    }
}
