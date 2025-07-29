namespace KSTraders.Models.Purchase
{
    public class PurchaseViewModel
    {
        public PurchaseMasterModel PurchaseMaster { get; set; }
        public List<PurchaseItemModel> PurchaseDetails { get; set; }

        public PurchaseViewModel()
        {
            PurchaseDetails = new List<PurchaseItemModel>();
        }
    }
}
