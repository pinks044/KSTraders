using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.Buyer
{
    #region View Models

    // Displaying full buyer details
    public class BuyerViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Address1 { get; set; }
        public string? Address2 { get; set; }

        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }

        public string? Pincode { get; set; }

        public string? MobileNumber { get; set; }
        public string? AlternateNumber { get; set; }

        public string? GSTNumber { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

    // Buyer list page with pagination, filtering, and sorting
    public class BuyerListViewModel
    {
        public List<BuyerViewModel> Buyers { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool? IsActive { get; set; }
        public string SearchTerm { get; set; }

        public string Status { get; set; }
        public string SortOrder { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }

    #endregion

    #region Insert/Update Models

    // For inserting new buyer
    public class BuyerInsertModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(255)]
        public string? Address1 { get; set; }

        [StringLength(255)]
        public string? Address2 { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? State { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(20)]
        public string? Pincode { get; set; }

        [Phone]
        public string? MobileNumber { get; set; }

        [Phone]
        public string? AlternateNumber { get; set; }

        [StringLength(50)]
        public string? GSTNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }

    // For updating existing buyer
    public class BuyerUpdateModel : BuyerInsertModel
    {
        [Required]
        public int Id { get; set; }

        public bool IsActive { get; set; }
    }

    #endregion

    #region Utility

    // Toggle active/inactive status
    public class ToggleStatusRequest
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }

    #endregion
}
