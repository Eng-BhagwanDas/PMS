using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class RegistrationPaymentCommon
    {
        public Registration registration { get; set; }

        public List<PaymentHistory> paymentHistories { get; set; }
    }
}