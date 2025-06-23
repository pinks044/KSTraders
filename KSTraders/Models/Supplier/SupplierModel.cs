using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.Supplier
{
    public class SupplierModel
    {
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Supplier Name is required.")]
        [StringLength(100, ErrorMessage = "Supplier Name cannot exceed 100 characters.")]
        public string SupplierName { get; set; }

        [StringLength(200, ErrorMessage = "Address 1 cannot exceed 200 characters.")]
        public string? Address1 { get; set; }

        [StringLength(200, ErrorMessage = "Address 2 cannot exceed 200 characters.")]
        public string? Address2 { get; set; }

        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        public string? State { get; set; }

        [RegularExpression(@"^$|^\d{5,6}$", ErrorMessage = "Zipcode must be 5 or 6 digits.")]
        public string? Zipcode { get; set; }

        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string? Country { get; set; }

        [RegularExpression(@"^$|^\d{10}$", ErrorMessage = "Phone Number must be exactly 10 digits.")]
        public string? PhoneNumber { get; set; }

        [RegularExpression(@"^$|^\d{10}$", ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        public string? MobileNo { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string? Email { get; set; }

        public bool? IsActive { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
