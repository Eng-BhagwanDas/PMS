using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Transfer
    {
        public int Transfer_Id { get; set; }
        public string RegNumber { get; set; }

        public int Transfer_From { get; set; }
        public int Transfer_To { get; set; }
        public int Transfer_Fee { get; set; }
        public DateTime Transfer_Date { get; set; }

        public int Project_Id { get; set; }

        public string Transfered_By { get; set;}

        public int Cust_ID { get; set; }

        public string Name { get; set; }

        public int Inventory_Id { get; set; }

        public string Transfer_From_Name { get; set; }

        public string Transfer_To_Name { get; set; }

        public string Transfer_From_Profile_Path { get; set; }
        public string Transfer_From_Profile_Name { get; set; }

        public string Transfer_To_Profile_Name { get; set; }

        public string ImagePath { get; set; }

        public string Transfer_To_Profile_Path { get; set; }
    }
}