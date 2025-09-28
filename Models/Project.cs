using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class Project
    {
        public   int Project_Id { get; set; }
        public  string Project_Name { get; set; }

        public string Project_Description { get; set; }

        public string Project_Location { get; set; }

        public string Project_City { get; set; }

        public DateTime StartingDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}