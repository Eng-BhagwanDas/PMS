using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models.Projects
{
    public class PhaseModel
    {
        public int PhaseId { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName  { get; set; }
        public string PhaseName { get; set; }
        public string PhaseDescription { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}