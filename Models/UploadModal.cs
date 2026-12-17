using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CheatSheet.Models
{
    public class UploadModal
    {
        public long? DocId { get; set; }
        public string FinancialYear { get; set; }
        public string Quarter { get; set; }
        public string FactType { get; set; }
        public string FileName { get; set; }
        public int? DeptId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
    }
}