using System;
using System.ComponentModel.DataAnnotations;

namespace Property_Management_System.Models
{
    public class WalletDetails
    {
        public int WalletDetail_Id { get; set; }

        public string CreatedBy { get; set; }

        public string Wallet_Id { get; set; }

        public int Cust_ID { get; set; }

        [Required]
        public int Amount { get; set; }

        [Required]
        public string Medium { get; set; }

        [Required]
        public string Description { get; set; }

        public string Check_Number { get; set; }

        public DateTime CheckDate { get; set; }
        public string BankName { get; set; }

        public DateTime depositedOn { get; set; }

        public string depositedBy { get; set; }
    }
}
