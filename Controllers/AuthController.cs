using BG.DAL;
using BG.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;

namespace BG.Controllers
{
    public class AuthController : Controller
    {
        // GET: Auth
        public ActionResult Index(string DomainId, bool IsDiffUser = false)
        {

            ClsResponse clsResponse = new ClsResponse();
            UserInfo _userInfo = new UserInfo();
            LoginDAL ObjDAL = new LoginDAL();
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAP"].ToString();
                DirectorySearcher mySearcher;
                SearchResult resEnt;

                string ADUserAccess = string.Empty;
                string SecurityPwd = string.Empty;


                if (string.IsNullOrEmpty(DomainId) && !IsDiffUser)
                {
                    DomainId = getUser();
                    ADUserAccess = DomainId;
                }

                if (!string.IsNullOrEmpty(DomainId))
                {
                        ADUserAccess = ConfigurationManager.AppSettings["LDAPUSer"].ToString();
                        SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();

                    DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd, AuthenticationTypes.Secure);

                    string strAccountFilter = "samaccountname";
                    string strSearch = strAccountFilter + "=" + DomainId;

                    DirectorySearcher dsSystem = new DirectorySearcher(de, strSearch);
                    SearchResult srResult = dsSystem.FindOne();
                    var emailId = "";
                    if (srResult != null)
                    {
                        if (srResult.Properties.Contains("mail"))
                            _userInfo.EmailId = emailId = srResult.Properties["mail"][0].ToString() ?? "";
                    }


                    List<UserInfo> _userInfoList = ObjDAL.GetUserAuthorisationBG(emailId);

                    if (_userInfoList.Count != 0)
                    {
                        UserInfo _sapUserInfo = ObjDAL.GetEmployeeCodeAndName(emailId);

                        Session["empCode"] = _userInfo.EmpCode = _sapUserInfo.EmpCode;
                        Session["DomainID"] = _userInfo.DomainID = _sapUserInfo.DomainID;
                        Session["empName"] = _userInfo.Name = _sapUserInfo.Name;
                        Session["userId"] = _userInfo.userId = _userInfoList[0].userId;
                        Session["RoleId"] = _userInfo.RoleId = _userInfoList[0].RoleId;

                        Session["_UserInfo"] = _userInfo;

                        if (!string.IsNullOrEmpty(_sapUserInfo.EmpCode))
                        {
                            return RedirectToAction("Index", "Task");
                        }
                        else
                        {
                            clsResponse.Msg = "Unable to fetch user details.  Please contact IT Admin.";
                            clsResponse.IsWarn = true;
                        }
                    }
                    else
                    {
                        clsResponse.Msg = "Not an authorised user.  Please contact IT Admin.";
                        clsResponse.IsWarn = true;
                    }
                    TempData["ResultMessage"] = clsResponse;
                }
            }
            catch (Exception ex)
            {
                clsResponse.Msg = "Wrong Username or Password.- " + ex.Message.ToString();
                clsResponse.IsWarn = true;
            }
        
            //TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
            

        }


        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            var user = HttpContext.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }
    }
}