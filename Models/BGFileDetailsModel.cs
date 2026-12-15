using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Models
{
    public class BGFileDetailsModel
    {
        public long FileId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}