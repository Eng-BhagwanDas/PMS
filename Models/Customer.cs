using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Web;

namespace Property_Management_System.Models
{
    public class Customer
    {
        public int Cust_ID { get; set; }

        public string CreatedBy { get; set; }

        public string ModifiedBy { get; set; }

        public string Name { get; set; }

        [Display(Name = "First Name")]
        public string Cust_Fname { get; set; }

        [Display(Name = "Last Name")]
        public string Cust_Lname { get; set; }

        [Display(Name = "CNIC")]
        [Required(ErrorMessage = "CNIC is required.")]
        [StringLength(15, ErrorMessage = "CNIC cannot be longer than 13 characters.")]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "Invalid CNIC format. Please use the format: 12345-1234567-1")]
        public string Cust_CNIC { get; set; }

        [Display(Name = "Phone")]
        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(12, ErrorMessage = "Phone number cannot be longer than 11 digits.")]
       
        public string Cust_Phone { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email address is required.")]
        [StringLength(255, ErrorMessage = "Email address cannot be longer than 255 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Cust_Email { get; set; }

        [Display(Name = "Address")]
        public string Cust_Address { get; set; }

        [Display(Name = "Gender")]
        public string Cust_Gender { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? Cust_DOB { get; set; }

        [Display(Name = "NextKin First Name")]
        public string NK_Fname { get; set; }

        [Display(Name = "NextKin Last Name")]
        public string NK_Lname { get; set; }

        [Display(Name = "NextKin CNIC")]
        public string NK_CNIC { get; set; }

        [Display(Name = "NextKin Phone")]
        public string NK_Phone { get; set; }

        [Display(Name = "NextKin Email")]
        public string NK_Email { get; set; }

        [Display(Name = "Relation with NextKin")]
        public string NK_Relation { get; set; }

        [Display(Name = "NextKin Address")]
        public string NK_Address { get; set; }

        public int UploadFileId { get; set; }

        public int Cust_UploadFileId { get; set; }

        public string Cust_UploadFileName { get ; set; }    

        public int FileType { get; set; }

        public string FileName { get ; set; }

        public HttpPostedFileBase File { get; set; }
    }
}
