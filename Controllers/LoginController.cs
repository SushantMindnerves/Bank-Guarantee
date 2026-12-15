using BG.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BG.DAL;
using System.DirectoryServices;

namespace BG.Controllers
{
    public class LoginController : Controller
    {
        LoginDAL ObjDAL = new LoginDAL();

        // GET: Login
        public ActionResult Index(bool isDiffUser = false)
        {

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            return View(new UserInfo());
        }
        [HttpPost]
        public ActionResult ValidateUser(UserInfo _userInfo)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAP"].ToString();
                DirectorySearcher mySearcher;
                SearchResult resEnt;
                string ADUserAccess = _userInfo.DomainID;
                string SecurityPwd = _userInfo.Password;
                if (ConfigurationManager.AppSettings["MasterPwd"].ToString().Equals(_userInfo.Password))
                {
                    ADUserAccess = ConfigurationManager.AppSettings["LDAPUSer"].ToString();
                    SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }

                DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd, AuthenticationTypes.Secure);

                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + _userInfo.DomainID;

                DirectorySearcher dsSystem = new DirectorySearcher(de, strSearch);
                SearchResult srResult = dsSystem.FindOne();
                var emailId = "";
                if (srResult != null)
                {
                    if (srResult.Properties.Contains("mail"))
                        _userInfo.EmailId = emailId = srResult.Properties["mail"][0].ToString() ?? "";
                }

                //var emailId = GetProperty(resEnt, "mail");
                List<UserInfo> _userInfoList = ObjDAL.GetUserAuthorisationBG(emailId);

                if (_userInfoList.Count != 0)
                {
                    UserInfo _sapUserInfo = ObjDAL.GetEmployeeCodeAndName(emailId);

                    Session["empCode"] = _userInfo.EmpCode = _sapUserInfo.EmpCode;
                    Session["DomainID"] = _userInfo.DomainID = _sapUserInfo.DomainID;
                    Session["empName"] = _userInfo.Name = _sapUserInfo.Name;
                    Session["userId"] = _userInfo.userId = _userInfoList[0].userId;
                    Session["RoleId"] = _userInfo.RoleId = _userInfoList[0].RoleId;
                    //_userInfo.RoleId = _userInfoList[0].RoleId;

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
            }
            catch (Exception ex)
            {
                clsResponse.Msg = "Wrong Username or Password.- " + ex.Message.ToString();
                clsResponse.IsWarn = true;
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public ActionResult LogOut()
        {
            Session["empCode"] = null;
            Session["empName"] = null;
            Session["userId"] = null;
            Session["_UserInfo"] = null;
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }
    }
}