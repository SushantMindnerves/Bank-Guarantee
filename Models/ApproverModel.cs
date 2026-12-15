using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class ApproverModel
    {
        public long Id { get; set; }
        public string ApproverName{ get; set; }
        public string ApproverEmail{ get; set; }
        public string DomainId{ get; set; }
        public string DeptName{ get; set; }
    }
}