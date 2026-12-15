using BG.DAL;
using BG.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        AdminDAL ObjAdm;
        public AdminController()
        {
            ObjAdm = new AdminDAL();
        }
        public ActionResult Index()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMessage = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var _Approverlst = ObjAdm.GetApproverList();
            return View(_Approverlst);
        }
        public ActionResult Create( long ApproverId=0)
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMessage = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            AdminModel objAdmApprover = new AdminModel();
            ViewBag.DeptList = ObjAdm.GetDeptDetails();
            DataTable dtApp = ObjAdm.GetApproverDetails(ApproverId);
            if (dtApp.Rows.Count > 0)
            {
                objAdmApprover.ApproverId = Convert.ToInt32(dtApp.Rows[0]["ApproverId"]);
                objAdmApprover.ApproverName = dtApp.Rows[0]["ApproverName"].ToString()+"("+ dtApp.Rows[0]["ApproverEmpCode"].ToString()+")";
                objAdmApprover.ApproverEmail = dtApp.Rows[0]["ApproverEmail"].ToString();
                objAdmApprover.ApproverDomain = dtApp.Rows[0]["ApproverDomain"].ToString();
                objAdmApprover.ApproverCode = dtApp.Rows[0]["ApproverEmpCode"].ToString();
                objAdmApprover.DeptId =Convert.ToInt64(dtApp.Rows[0]["DeptId"]);
            }
            return View(objAdmApprover);
        }
        [HttpPost]
        public ActionResult Create(AdminModel _AdminUSerAccess)
        {
            ClsResponse objRes = new ClsResponse();
            long res = 0;
            try
            {
                UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
                _AdminUSerAccess.CreatedBy = usr.DomainID;
                _AdminUSerAccess.ModifiedBy = usr.DomainID;


                string[] EmpDetails = _AdminUSerAccess.ApproverName.Split('(');
                _AdminUSerAccess.ApproverName = EmpDetails[0].ToString();

                #region DeptNameAndLevel
                if (_AdminUSerAccess.DeptId==1)
                {
                    _AdminUSerAccess.DeptName = "CFO";
                    _AdminUSerAccess.ApproverLevel= 1;
                }
                else if (_AdminUSerAccess.DeptId == 2)
                {
                    _AdminUSerAccess.DeptName = "Legal";
                    _AdminUSerAccess.ApproverLevel = 2;
                }
                else if (_AdminUSerAccess.DeptId == 3)
                {
                    _AdminUSerAccess.DeptName = "Initiator Head";
                    _AdminUSerAccess.ApproverLevel = 3;
                }
                else if (_AdminUSerAccess.DeptId == 4)
                {
                    _AdminUSerAccess.DeptName = "Controller";
                    _AdminUSerAccess.ApproverLevel = 4;
                }
                else if (_AdminUSerAccess.DeptId == 5)
                {
                    _AdminUSerAccess.DeptName = "Corporate Finance - Initial";
                    _AdminUSerAccess.ApproverLevel = 5;

                }
                else if (_AdminUSerAccess.DeptId == 6)
                {
                    _AdminUSerAccess.DeptName = "Treasury";
                    _AdminUSerAccess.ApproverLevel = 6;
                }
                else if (_AdminUSerAccess.DeptId == 7)
                {
                    _AdminUSerAccess.DeptName = "Corporate Finance - Final";
                    _AdminUSerAccess.ApproverLevel = 7;

                }
                #endregion


                res = ObjAdm.AdminUserAcces_InsUpd(_AdminUSerAccess);
                if (res == 1)
                {
                    objRes.IsSuccess = true;
                    objRes.Msg = "Details Submitted Sucessfully !!";
                }
                else if (res == 0)
                {
                    objRes.IsSuccess = false;
                    objRes.Msg = "Record Already Exist!!";
                }
                else if (res == 2)
                {
                    objRes.IsSuccess = true;
                    objRes.Msg = "Details Updated Sucessfully!!";
                }
                else
                {
                    objRes.IsSuccess = false;
                    objRes.Msg = " Error Occured Admin User Details. please Try Again! !!";
                }
            }
            catch (Exception ex)
            {

                objRes.IsSuccess = false;
                objRes.Msg = ex.Message;
            }
            TempData["ResultMessage"] = objRes;
            // return RedirectToAction("Index");
            string ReturnPage = string.Empty;
            if (res == 1 || res == 2)
            {
                ReturnPage = "Index";
            }
            else if (res == 0)
            {
                ReturnPage = "Create";
            }
            return RedirectToAction(ReturnPage);
        }
        public JsonResult GetAdminEmpList(string EmployeeName, string SerachBy)
        {
            try
            {
                var result = ObjAdm.Adm_GetEmployeeList(EmployeeName, SerachBy);

                string JSONString = string.Empty;
                JSONString = JsonConvert.SerializeObject(result);

                return Json(JSONString, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(string.Empty, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetAdmEmpDetails(string EmpCodeName)
        {
            return new JsonResult { Data = ObjAdm.AUA_GetEmployeeDetails(EmpCodeName), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        [HttpPost]
        public ActionResult Delete(long ApproverId)
        {
            ClsResponse objRes = new ClsResponse();
            long res = 0;
            try
            {
                UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
                
                string ModifiedBy = usr.DomainID;


                res = ObjAdm.AdminUserAcces_Delete(ApproverId,ModifiedBy);
                if (res == 1)
                {
                    objRes.IsSuccess = true;
                    objRes.Msg = "Data Deleted Sucessfully !!";
                }
                
            }
            catch (Exception ex)
            {

                objRes.IsSuccess = false;
                objRes.Msg = ex.Message;
            }
            TempData["ResultMessage"] = objRes;
            return RedirectToAction("Index");
           
        }
    }
}