using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Users
    {
        public int User_Id { get; set; }

        [Required]
        [StringLength(50)]
        public string User_Fname { get; set; }

        [Required]
        [StringLength(50)]
        public string User_Lname { get; set; }

        [Required]
        [StringLength(15)]
        public string User_Phone { get; set; }

        [Required]
        [StringLength(10)]
        public string User_Gender { get; set; }

        [StringLength(255)]
        public string User_Address { get; set; }

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string User_Email { get; set; }

        [Required]
        public int Role_Id { get; set; }

        public string Role_Name { get; set; }
        public string Picture { get; set; }

        [Required]
        [StringLength(50)]
        public string CreatedBy { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }

        [StringLength(50)]
        public string ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}