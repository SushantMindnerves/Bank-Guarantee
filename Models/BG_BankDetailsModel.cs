using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class BG_BankDetailsModel
    {
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string AccountNo { get; set; }
    }

    public class BankDetailsModel
    {
        public long Bank_Id { get; set; }
        public string co_code { get; set; }
        public string BankName { get; set; }

    }
    public class BranchDetailsModel
    {
        public long Branch_Id { get; set; }
        public long Bank_Id { get; set; }
        public string BranchName { get; set; }
      

    }
    public class AccountDetailsModel
    {
        public long Branch_Id { get; set; }
        public long Account_Id { get; set; }
        public string Account_Number { get; set; }
        public string IFSCCode { get; set; }

    }
}