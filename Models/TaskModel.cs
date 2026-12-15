using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class TaskModel
    {
        public long SrNo { get; set; }
        public long RequestId { get; set; }
        public string Status { get; set; }
        public string StatusId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string BGAmount { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestPendingUser { get; set; }
        public string NextUserDept { get; set; }
        public string NextApproverLevel { get; set; }
        public string InitiatorInfo { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public string BGSoftNo { get; set; }
    }
}