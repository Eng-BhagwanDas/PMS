using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class CustomerUploadModel
    {
        public int hidCustId { get; set; }

        public List<Customer> Customers { get; set; }
    }
}