using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class MailRequestDetailsModel
    {
        public long RequestId { get; set; }
       
        public long BgId { get; set; }
        public string ProjectState { get; set; }
        public string ProjectSite { get; set; }
        public string CustomerName { get; set; }
        public int StatusId { get; set; }
        public string BGSoftwareNo { get; set; }
        public string CompanyName  { get; set; }
        public string RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string TypeOfBG { get; set; }
        public decimal BGAmount { get; set; }
        public string BGCurrency { get; set; }
        public string ExpiryDate { get; set; }
        public string ClaimDate { get; set; }
        public string BGRelease { get; set; }
        public string PurposeOfBG { get; set; }


    }
}