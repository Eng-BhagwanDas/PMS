using Microsoft.SqlServer.Server;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Property_Management_System.Models
{
    public class Registration
    {
        public int BookingId { get ; set; }

        public int Project_Id { get; set; }

        public string Project { get; set; }

        [Required(ErrorMessage = "Please select a schedule")]
        public string createschedule_id { get; set; }

        public string Schedule_name { get; set; }

        public string CreatedBy { get; set; }

        public string ModifiedBy { get; set; }
        public int Reg_Id { get; set; }

        [Display(Name = "Registration Number")]
        public string RegNumber { get; set; }

        [Display(Name = "Application Number")]
        public string AppNumber { get; set; }

        [Display(Name = "Customer")]
        public int Cust_ID { get; set; }

        [Display (Name = "Customer Name")]
        public string Cust_Name { get; set;}

        public string Name { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        [Display(Name = "Type")]
        public int TypeId { get; set; }

        public string TypeName { get; set; }

        [Display(Name = "Inventory")]
        public int Inventory_ID { get; set; }

        public string inventoryname { get; set; }

        public string Description { get; set; }
        
        [Display(Name ="DownPayment")]
        public int DownPayment { get; set; }

        [Display(Name = "Registration Date")]
        [DataType(DataType.Date)]
        public DateTime Reg_date { get; set; }

        public DateTime due_date { get; set; }

        public int PaymentType_Id { get; set; }

        public string ExtraAmountReason { get ; set; }  

        public int UploadFileId { get ; set; }

        public string FileName { get; set; }

        public int FileType { get; set; }

        public string FileTypeName { get; set; }


        public int RegistrationUploadFile_Id { get; set; }

        public string RegistrationUploadFile_Name { get;set; }

    }
}
