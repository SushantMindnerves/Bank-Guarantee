using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class BGListModel
    {
        public long BankId { get; set; }
        public string BGType { get; set; }
        public string SBU { get; set; }
        public string Vertical { get; set; }
        public string BenName { get; set; }
      public string CompCode_Name { get; set; }
        public string BGAmount{ get; set; }
      public string BGCurrency{ get; set; }
      public string ExRate { get; set; }
      public string ConValue { get; set; }
      public string ExpiryDate { get; set; }
      public string ValidityDate { get; set; }
      public string PurposeOfBG { get; set; }
      public string BGRelease { get; set; }
      public string CreatedOn { get; set; }
    }
}