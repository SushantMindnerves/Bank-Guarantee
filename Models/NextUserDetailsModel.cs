using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class NextUserDetailsModel
    {
        public string NextUserName { get; set; }
        public string NextUserEmail { get; set; }
        public string NextUserDomain { get; set; }
        public string NextUserDept { get; set; }
        public string CurrentUserDept { get; set; }
    }
}