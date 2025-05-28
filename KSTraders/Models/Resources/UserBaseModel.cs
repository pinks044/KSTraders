using System;
using System.ComponentModel.DataAnnotations;

namespace KSTraders.Models.Resources
{
    // 🔹 Base model for shared fields
    public class UserBaseModel
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

 
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsLocked { get; set; } = false;
    }

    // 🔸 Model for inserting a new user
    public class UserInsertModel : UserBaseModel
    {
        public int CreatedBy { get; set; }
    }

    // 🔸 Model for updating an existing user
    public class UserUpdateModel : UserBaseModel
    {
        public int UserId { get; set; }
        public int ModifiedBy { get; set; }
    }

    // 🔸 Model for viewing user details
    public class UserViewModel : UserBaseModel
    {
        public int UserId { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public int ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
