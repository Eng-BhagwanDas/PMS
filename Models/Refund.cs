using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Refund
    {
        internal string Project_Name;

        public int Refund_Id { get; set; }
        public string RegNumber { get; set; }
        public int Cust_ID { get; set; }
        public int Refund_Amount { get; set; }

        public int Refund_Fee { get; set; }
        public DateTime Refund_Date { get; set; }
        public string Refunded_By { get; set; }

        public int Project_Id { get; set; }

        public int Inventory_Id { get; set; }

        public string Name { get; set; }
    }
}