using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class CustomerCodeDetailsModel
    {
        public long CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCode_CustomerName { get; set; }
    }
}