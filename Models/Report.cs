using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Report
    {
        // Surcharge
        public int Cust_ID { get; set; }
        public int TotalSurcharge { get; set; }
        public string RegNumber { get; set; }
        public string Status { get; set; }
        public string CustomerName { get; set; }

        // Registration
        public int Reg_Id { get; set; }
        public string AppNumber { get; set; }
        public int Inventory_Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
       
        public string Reg_Status { get; set; }
        public int Active { get; set; }


        //WaveOff
        public int TotalWaveOff { get; set; }
        public int Surcharge { get; set; }

        public string AddedBy { get; set; }

        public DateTime WavedOffDate { get ; set; }

        //Paid Surcharge
        public int TotalSurchargePaid { get; set; }

        public DateTime PaymentDate { get; set; }


        //welcome report
        public string  Project_Name { get; set; }
        public string CategoryName { get; set; }

        public string TypeName { get; set; }

        public string inventoryName { get; set; }

        public string Cust_CNIC { get; set; }

        public string Cust_Email { get; set; }

        public string Cust_Address { get; set; }

        public string Cust_Phone { get; set; }

        public string size_sqft { get; set; }
        public string Reg_date { get; set; }


        public string number { get; set; }  
        public string sector { get; set; }  
        public string Block { get; set; }  
        public string Phase { get; set; }  
        public string PlotCategory { get; set; }  
    }
}
