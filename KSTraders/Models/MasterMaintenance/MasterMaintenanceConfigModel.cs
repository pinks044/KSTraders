using System;
using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.MasterMaintenance
{
    public class MasterMaintenanceConfigModel
    {
        public string SelectedMaster { get; set; } // "Unit" or "Transport"

        // For Unit Master
        public UnitConfigModel UnitConfig { get; set; }

        // For Transport Master
        public TransportConfigModel TransportConfig { get; set; }

        // Lists for grid display
        public List<UnitConfigModel> UnitList { get; set; }
        public List<TransportConfigModel> TransportList { get; set; }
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


    public class TransportConfigModel   
    {
        public int TransportId { get; set; }

        [Required(ErrorMessage = "Transport Name is required.")]
        [StringLength(200)]
        public string TransportName { get; set; }

        [StringLength(100)]
        public string ContactPerson { get; set; }

        [StringLength(20)]
        [Phone]
        public string MobileNumber { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(200)]
        public string AddressLine1 { get; set; }

        [StringLength(200)]
        public string AddressLine2 { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string State { get; set; }

        [StringLength(10)]
        public string Pincode { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        public int SequenceNo { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

    public class TransportStatusRequest
    {
        public int TransportId { get; set; }
        public bool IsActive { get; set; }
        public int LoggedInUserId { get; set; }
    }
}
