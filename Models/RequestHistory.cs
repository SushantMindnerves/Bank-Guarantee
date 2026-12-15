using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class RequestHistory
    {
        public long ActivityId { get; set; }
        public long RequestId { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string EmpDomain { get; set; }
        public string EmpEmail { get; set; }
        public long Status { get; set; }
        public string StatusName { get; set; }
        public long CurrUserApproverLevel { get; set; }
        public string CurrUserApproverRole { get; set; }
        public string NextDepartment { get; set; }
        public long NextApproverLevel { get; set; }
        public string Remarks { get; set; }
        public string Note { get; set; }
        public DateTime ActionTakenOn { get; set; }
        public string ActionTakenBy { get; set; }
    }
}