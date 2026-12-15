using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class MailRequestBankDetailsModel
    {
        
      public long  RequestId { get; set; }
      public string Limit { get; set; }
      public decimal BGAmount { get; set; }
      public string BGCurrency { get; set; }
      public string EXRate { get; set; }
      public decimal ConValueInINR { get; set; }
      public decimal CommisionAmount { get; set; }
      public string GST { get; set; }
      public decimal TotalCommAmount { get; set; }
      public string BankName { get; set; }
      public string BranchName { get; set; }
      public string AcountNumber { get; set; }
      public string IFSC { get; set; }
      public string BGNo { get; set; }
      public string IssueDate { get; set; }
      public string ActualBGCommisionAmount { get; set; }
      public string ExpiryDate { get; set; }
      public string ClaimDate { get; set; }
       public string stringCFRemarks { get; set; }
       public string BeneficiaryName { get; set; }

    }
}