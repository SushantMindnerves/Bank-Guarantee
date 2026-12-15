using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class BGModel
    {
        public long RequestId { get; set; }
        public long BgId { get; set; }
        public int StatusId { get; set; }
        public string SoftNo { get; set; }
        public string RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string BGSoftwareNo { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string ProjectSite { get; set; }
        public string ProjectStateId { get; set; }
        public string ProjectSiteId { get; set; }
        public string ProjectState { get; set; }
        public string FileType { get; set; }
        public string InitiatorRemarks { get; set; }
        public string UserDepartment { get; set; }
        public string InitiatorRemarks_Approver { get; set; }
        public bool Approved { get; set; }
        public string InitiatorNote { get; set; }

        public List<BGListModel> _BGlst { get; set; }

    }
}