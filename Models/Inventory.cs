using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace Property_Management_System.Models
{
    public class Inventory
    {
        [Display(Name = "Inventory ID")]
        public int Inventory_ID { get; set; }

        public DateTime UploadedDate { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set;}

        public string ModifiedON { get; set; }

        [Display(Name = "Project ID")]
        public int Project_Id { get; set; }

        public string Project {  get; set; }

        [Display(Name = "Category ID")]
        public int CategoryId { get; set; }

        public string Category { get; set; }

        [Display(Name = "Type ID")]
        public int TypeId { get; set; }

        public string Type { get; set; }

        [Display(Name = "Phase")]
        public string Phase { get; set; }

        [Display(Name = "Sector")]
        public string Sector { get; set; }

        [Display(Name = "Block")]
        public string Block { get; set; }

        [Display(Name = "Number")]
        public string Number { get; set; }

        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "Size (sq ft)")]
        public decimal Size_SqFt { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Booking Amount")]
        public decimal Booking_Amount { get; set; }

        [Display(Name = "Downpayment")]
        public decimal Downpayment { get; set; }

        public int Status { get; set; }

        public List<string> PlotCategory { get; set; }


        [Display(Name = "Excel Row")]
        public int ExcelRow { get; set; }

        [Display(Name = "Validation Errors")]
        public List<string> ValidationErrors { get; set; }

        [Display(Name = "Upload File")]
        public HttpPostedFileBase File { get; set; }
    }
}
