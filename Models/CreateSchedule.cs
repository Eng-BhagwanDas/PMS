using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class CreateSchedule
    {
        public string createschedule_id { get; set; }

        public string Schedule_name { get; set; }

        public string description { get; set; }

        public int TotalAmount { get; set; }    

        public int CategoryId { get; set; } 

        public int TypeId { get ; set; }  
        
        public string CategoryName { get; set; }
        public string   TypeName { get; set; }
    }
}