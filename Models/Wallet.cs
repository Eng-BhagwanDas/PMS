using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Wallet
    {
        public String Wallet_Id { get; set; }
        public int Cust_ID { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string Medium { get; set; }
        public string Check_Number { get; set; }
        public string Bank_Name { get; set; }

        public int WalletAmount { get; set; }

        public string Name { get ; set; }

        public DateTime createdOn { get ; set; }
    }

}