

namespace BG.Models
{
    public class UserInfo
    {
        public long userId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string EmailId { get; set; }
        public string Roles { get; set; }
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string Manager { get; set; }
        public string Mobile { get; set; }
        public string Department { get; set; }
        public string Grade { get; set; }
        public string EmpCode { get; set; }
        public string Telephone { get; set; }
        public string location { get; set; }
        public string Segment { get; set; }
        public int ManagerCount { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }
}