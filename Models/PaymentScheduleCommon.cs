using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class PaymentScheduleCommon
    {
        public CreateSchedule createSchedule { get; set; }

        public List<PaymentsSchedule> paymentsSchedules { get; set; }
    }
}