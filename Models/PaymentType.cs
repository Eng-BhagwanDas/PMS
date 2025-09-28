using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class PaymentType
    {
        public int PaymentType_Id { get; set; }
        public string PaymentType_Name { get; set; }
        public string PaymentType_Description { get; set; }
    }
}