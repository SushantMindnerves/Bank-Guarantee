using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class AdminModel
    {
        public long ApproverId { get; set; }
        public long DeptId { get; set; }
        public string DeptName { get; set; }
        public string ApproverName { get; set; }
        public string ApproverCode { get; set; }
        public string ApproverDomain { get; set; }
        public string ApproverEmail { get; set; }
        public long ApproverLevel { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }
}