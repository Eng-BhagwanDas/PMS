using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class PaymentsSchedule
    {
       

        public int paymentschedule_id { get; set;}

        public int paymenttype_id { get; set;  }

        public int Amount { get; set; } 

        public int MonthsGap { get; set; }

        public int TotalInstallments { get; set; }

        public int TotalAmounttobePaid { get; set; }



    }
}