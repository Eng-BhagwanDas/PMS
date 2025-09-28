using Antlr.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class PaymentHistory
    {
        public int PaymentId { get; set; }
        public int Project_Id { get; set; }

        public string Project { get; set; }

        public string Project_Name { get; set; }

        public string CreatedBy { get; set; }

        public DateTime DueDate { get; set; }

        public string DisplayDueDate { get; set; }

        public int Reg_Id { get; set; }

        public string AppNumber { get; set; }

        public int Cust_ID { get; set; }

        public string Name { get; set; }

        public int Inventory_Id { get; set; }

        public string Inventorydetail { get; set; }

        public  string number { get; set; }
        public  string block { get; set; }
        public  string sector { get; set; }
        public  string phase { get; set; }

        public string RegNumber { get; set; }

        public int PaymentType_Id { get; set; }

        public string PaymentType_Name { get; set; }

        public string DisplayPaymentType { get; set; }

        public int Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string DisplayPaymentDate { get; set; }

        public int TotalAmount { get; set; }

        public DateTime LatestPaymentDate { get; set; }

        public string Status { get; set; }

        public int PaidAmount { get; set; }

        public string ExtraAmountReason { get; set; }

        public int Surcharge { get; set; }

        public string Paidby { get; set; }

        public int RemainingAmount { get; set; }

        public string InventoryDetails { get; set; }

        public string CategoryName { get; set; }

        public string TypeName { get; set; }

        public string PlotCategory { get; set; }

        public string Cust_CNIC { get; set; }

        public string Cust_Email { get; set; }

        public string Cust_Address { get; set; }

        public string Cust_Phone { get; set; }

        public DateTime PrintDate { get; set; }
        public string AmountInWords { get; internal set; }

        public int ChallanNo { get; set; }
    }
}