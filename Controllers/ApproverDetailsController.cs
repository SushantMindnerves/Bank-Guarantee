using BG.DAL;
using BG.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace BG.Controllers
{
    public class ApproverDetailsController : Controller
    {
        ApproverDAL ObjAppDal = new  ApproverDAL();
        HomeDAL ObjHome = new HomeDAL();
        MailConfig objmail = new MailConfig();
        long Version = 0;

        public ActionResult Approver(long RequestId)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMessage = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            //ViewBag.BankListDetails = ObjAppDal.GetBankDetailsList(RequestId);

            BGModel _BankGuranteeDetails = new BGModel();
            if (RequestId > 0)
            {
                _BankGuranteeDetails = ObjAppDal.GetBG_BasicDetails(RequestId);
                ViewBag.UploadedAttachment = ObjAppDal.GetBG_Attachments(RequestId, _BankGuranteeDetails.UserDepartment);
                ViewBag.RequestHistory = ObjAppDal.GetRequestHistoryDetails(RequestId);
                ViewBag.BGList = ObjAppDal.GetBG_BankGuranteeLstDetails(RequestId);

                BindDropdown(RequestId);
            }
           

            return View(_BankGuranteeDetails);
        }


        private void BindDropdown(long RequestId)
        {
            List<RequestHistory> objRequestHistory = new List<RequestHistory>();
            ViewBag._BGMasterList = ObjHome.GetBGList();
            ViewBag._BUMasterList = ObjHome.GetBUList();
            ViewBag._VerticalMasterList = ObjHome.GetVerticalList();
            ViewBag._CurrencyMasterList = ObjHome.GetCurrencyList();
            ViewBag._CompanyMasterList = ObjHome.GetCompanyList();
            ViewBag.StateList = ObjHome.GetStateList();

            //ViewBag.BankDetails = ObjAppDal.GetBG_BankDetails();
            foreach (var item in ViewBag.BGList)
            {
                string originalString = item.CompCode_Name;
                string numericPart = new string(originalString.Where(char.IsDigit).ToArray());
                ViewBag.co_code = numericPart;
                Session["ComapnyCode"] = numericPart;
            }
            ViewBag.BankDetails = ObjAppDal.GetBankDetails(ViewBag.co_code);
            ViewBag.BankListDetails = ObjAppDal.GetBankDetailsList(RequestId);

            ViewBag.MSTLimit = ObjAppDal.GetLimitDetails();
            //FileType
            objRequestHistory =ObjAppDal.GetLastApproverRequestHistoryDetails(RequestId);
            List<FileTypeModel> listFileType = new List<FileTypeModel>();

            if (objRequestHistory[0].NextDepartment == "Corporate Finance - Final" && objRequestHistory[0].NextApproverLevel == 7)
            {
                listFileType.Add(new FileTypeModel() { Text = "Final BG Copy", Value = "Final BG Copy" });
                listFileType.Add(new FileTypeModel() { Text = "Bank Advice", Value = "Bank Advice" });
                listFileType.Add(new FileTypeModel() { Text = "Calculations of BG", Value = "Calculations of BG" });
                listFileType.Add(new FileTypeModel() { Text = "Others", Value = "Others" });
                ViewBag.FileType = listFileType;
            }
            else
            {
                listFileType.Add(new FileTypeModel() { Text = "Contract", Value = "Contract" });
                listFileType.Add(new FileTypeModel() { Text = "Term sheet", Value = "Term sheet" });
                listFileType.Add(new FileTypeModel() { Text = "LOI", Value = "LOI" });
                listFileType.Add(new FileTypeModel() { Text = "Customer Bank Details", Value = "Customer Bank Details" });
                listFileType.Add(new FileTypeModel() { Text = "BG Draft", Value = "BG Draft" });
                listFileType.Add(new FileTypeModel() { Text = "Calculations of BG", Value = "Calculations of BG" });
                listFileType.Add(new FileTypeModel() { Text = "Others", Value = "Others" });
                ViewBag.FileType = listFileType;
            }
                

        }

        public JsonResult SubmitApproverDetails(long RequestId, string LstFileDetails, string Remarks,string InitiatorNote, string LstBankAccountDetails_CF1, string LstBankDetailsCF2, string LstBGDetails_CF1_CF2)
        {
            ClsResponse objRes = new ClsResponse();
           
            string filepath = string.Empty;
            string combinePath = string.Empty;
            string MStatus = "2";
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return null;
            }
            RequestId = ObjAppDal.SubmitApproverDetails(RequestId, Remarks,InitiatorNote,  usr.Name, usr.EmailId, usr.DomainID, usr.EmpCode, LstBankAccountDetails_CF1, LstBankDetailsCF2, LstBGDetails_CF1_CF2);
            if (RequestId > 0)
            {
                #region FileStore
            
                JavaScriptSerializer js = new JavaScriptSerializer();
                BGFileDetailsModel[] LstFileUpload = js.Deserialize<BGFileDetailsModel[]>(LstFileDetails);
                filepath = ConfigurationManager.AppSettings["FileUpload"].ToString();
                HttpFileCollectionBase files = Request.Files;
                for (int i = 0; i < LstFileUpload.Length; i++)
                {
                    string LstFileType = LstFileUpload[i].FileType;
                    string LstFileName = LstFileUpload[i].FileName;

                    for (int j = 0; j < files.Count; j++)
                    {
                        HttpPostedFileBase file = files[j];
                        string fname;
                        fname = file.FileName;
                        if (fname != null && fname != "")
                        {
                            if (LstFileName == fname)
                            {
                                combinePath = Path.Combine(filepath, fname);
                                if (System.IO.File.Exists(combinePath))
                                {
                                 long  ExtVersion = ObjHome.GetFileVersion(file.FileName); //get version
                                    Version = ExtVersion + 1;
                                    //fname = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.Now.ToString("ddMMyyyyhhmmtt") + Path.GetExtension(file.FileName);
                                    fname = "V"+ Version+ "_" +Path.GetFileNameWithoutExtension(file.FileName) + Path.GetExtension(file.FileName);
                                    combinePath = Path.Combine(filepath, fname);
                                    file.SaveAs(combinePath);
                                }
                                else
                                {
                                    fname = file.FileName;
                                    combinePath = Path.Combine(filepath, fname);
                                    file.SaveAs(combinePath);
                                }
                                long CerticateId = ObjHome.InsertBGFile(RequestId, fname, file.FileName, usr.DomainID, LstFileType, Version);
                                Version = 0;
                            }

                        }

                    }
                }
                #endregion

                #region MailSend
                BGModel _BankGuranteeDetails_Mail = new BGModel();
                _BankGuranteeDetails_Mail = ObjAppDal.GetBG_BasicDetails(RequestId);

                NextUserDetailsModel _NxtUsr = (NextUserDetailsModel)HttpContext.Session["_NextUserDetails"];

                objmail.SendMailsForApprover(RequestId, usr.Name, usr.EmailId, _NxtUsr.NextUserName, _NxtUsr.NextUserEmail, _NxtUsr.NextUserDept, _NxtUsr.CurrentUserDept);
                #endregion

                objRes.IsSuccess = true;
                objRes.Msg = "BG Details Approved Successfully .";
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went wrong..!";
            }
            TempData["ResultMessage"] = objRes;

            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public FileResult Download(string filename)
        {
            string filepath = ConfigurationManager.AppSettings["DownloadingPath"].ToString();
            string combinePath = Path.Combine(filepath, filename);
            var stream = new FileStream(combinePath, FileMode.Open);
            return File(stream, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }

        public JsonResult QueryToInitiator(long RequestId, string LstFileDetails, string Remarks,string InitiatorNote)
        {
            ClsResponse objRes = new ClsResponse();
            string filepath = string.Empty;
            string combinePath = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return null;
            }
            RequestId = ObjAppDal.QueryToInitiator(RequestId, Remarks, InitiatorNote, usr.Name, usr.EmailId, usr.DomainID, usr.EmpCode);
            if (RequestId > 0)
            {
                #region FileStore
               
                JavaScriptSerializer js = new JavaScriptSerializer();
                BGFileDetailsModel[] LstFileUpload = js.Deserialize<BGFileDetailsModel[]>(LstFileDetails);
                filepath = ConfigurationManager.AppSettings["FileUpload"].ToString();
                HttpFileCollectionBase files = Request.Files;
                for (int i = 0; i < LstFileUpload.Length; i++)
                {
                    string LstFileType = LstFileUpload[i].FileType;
                    string LstFileName = LstFileUpload[i].FileName;

                    for (int j = 0; j < files.Count; j++)
                    {
                        HttpPostedFileBase file = files[j];
                        string fname;
                        fname = file.FileName;
                        if (fname != null && fname != "")
                        {
                            if (LstFileName == fname)
                            {
                                combinePath = Path.Combine(filepath, fname);
                                if (System.IO.File.Exists(combinePath))
                                {
                                    long ExtVersion = ObjHome.GetFileVersion(file.FileName); //get version
                                    Version = ExtVersion + 1;
                                    fname = "V" + Version + "_" + Path.GetFileNameWithoutExtension(file.FileName) + Path.GetExtension(file.FileName);
                                    combinePath = Path.Combine(filepath, fname);
                                    file.SaveAs(combinePath);
                                }
                                else
                                {
                                    fname = file.FileName;
                                    combinePath = Path.Combine(filepath, fname);
                                    file.SaveAs(combinePath);
                                }
                                long CerticateId = ObjHome.InsertBGFile(RequestId, fname, file.FileName, usr.DomainID, LstFileType, Version);
                                Version = 0;
                            }

                        }

                    }
                }
                #endregion

                #region MailSend
                BGModel _BankGuranteeDetails_Mail = new BGModel();
                _BankGuranteeDetails_Mail = ObjAppDal.GetBG_BasicDetails(RequestId);

                NextUserDetailsModel _NxtUsr = (NextUserDetailsModel)HttpContext.Session["_NextUserDetails"];

                objmail.SendMailsForApprover(RequestId, usr.Name, usr.EmailId, _NxtUsr.NextUserName, _NxtUsr.NextUserEmail, _NxtUsr.NextUserDept, _NxtUsr.CurrentUserDept);
                #endregion

                objRes.IsSuccess = true;
                objRes.Msg = "Request back to Initiator Bucket Successfully .";
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went wrong..!";
            }


            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        //Kiran
        public ActionResult FillBranch(int BankId)
        {
            string CompanyCode = (string)HttpContext.Session["ComapnyCode"];
            var branches = ObjAppDal.GetBranchDetails(BankId, CompanyCode);
            ViewBag.branch = branches;
            return Json(branches, JsonRequestBehavior.AllowGet);
        }
        public ActionResult FillAccount(int BranchId)
        {
            string CompanyCode = (string)HttpContext.Session["ComapnyCode"];
            var accounts = ObjAppDal.GetAccountDetails(BranchId, CompanyCode);
            ViewBag.accounts = accounts;
            return Json(accounts, JsonRequestBehavior.AllowGet);
        }
    }
}