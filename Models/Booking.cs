using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace Property_Management_System.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int Project_Id { get; set; }

        public string Project { get; set; }

        public string CreatedBy { get; set; }

        public string ModifiedBy { get; set; }

        [Display(Name = "Application Number")]
        public string AppNumber { get; set; }

        [Required(ErrorMessage = "Select Customer")]
        [Display(Name = "Customer ID")]
        public int Cust_ID { get; set; }

        public string Name { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Display(Name = "Category ID")]
        public int CategoryId { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        [Display(Name = "Type ID")]
        public int TypeId { get; set; }

        [Display(Name = "Type Name")]
        public string TypeName { get; set; }

        public string Size { get; set; }

        public string Description { get; set; }

        [Display(Name = "Booking Amount")]
        public int BookingAmount { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }

        public bool Status { get; set; }

        public bool Active { get; set; }

        
    }
}
