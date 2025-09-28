using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Property_Management_System.Models
{
    public class FileRecords
    {
        public int SrNo { get; set; }

        public string FileName { get; set; }

        public DateTime UploadedDate { get; set; }

        public bool FileInUse { get; set; }
        public bool DeletionSuccess { get; set; }
    }
}