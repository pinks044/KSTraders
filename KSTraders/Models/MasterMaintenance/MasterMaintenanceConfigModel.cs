namespace KSTraders.Models.MasterMaintenance
{
    public class MasterMaintenanceConfigModel
    {
        public string SelectedMaster { get; set; } // "Unit" or "Transport"

        // For Unit Master
        public UnitConfigModel UnitConfig { get; set; }

        // For Transport Master
        //public TransportConfigModel TransportConfig { get; set; }

        // Lists for grid display
        public List<UnitConfigModel> UnitList { get; set; }
        //public List<TransportConfigModel> TransportList { get; set; }
    }
    public class UnitConfigModel
    {
        public int UnitId { get; set; }                   
        public string UnitName { get; set; }              
        public string UnitDescription { get; set; }       
        public int SequenceNo { get; set; }               
        public bool IsActive { get; set; }              

        // Audit Fields
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

    public class UnitStatusRequest
    {
        public int UnitId { get; set; }
        public bool IsActive { get; set; }
        public int LoggedInUserId { get; set; }
    }
}
