using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BG.Models;
using System.Web.Mvc;
using BG.DAL;
using System.IO;
using System.Configuration;
using Newtonsoft.Json;
using System.Security.Principal;
using System.Web.Script.Serialization;
using System.Data;
using System.Text.RegularExpressions;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.PeerToPeer;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Newtonsoft.Json.Linq;

namespace BG.Controllers
{
    public class HomeController : Controller
    {


        HomeDAL ObjHome = new HomeDAL();
        ApproverDAL ObjAppDal = new ApproverDAL();
        MailConfig objmail = new MailConfig();
        long Version = 0;

        public ActionResult Create(long RequestId = 0, string ActionType = null)
        {

            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return RedirectToAction("Index", "Login");
            }
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            Session["_ActionType"] = ActionType;


            BindDropdown(RequestId);
            BGModel objBG = new BGModel();
            if (RequestId > 0)
            {
                objBG = ObjAppDal.GetBG_BasicDetails(RequestId);
                ViewBag.UploadedAttachment = ObjAppDal.GetBG_Attachments(RequestId,"");
                // ViewBag.Attachments = ObjAppDal.GetBG_Attachments(RequestId);
                ViewBag.RequestHistory = ObjAppDal.GetRequestHistoryDetails(RequestId);
                ViewBag.BGList = ObjAppDal.GetBG_BankGuranteeLstDetails(RequestId);
            }
            objBG.RequestorName = usr.Name.ToString();
            objBG.RequestDate = DateTime.Now.ToString("dd/MM/yyyy");
            return View(objBG);
        }
        public ActionResult QueryToInitiator(long RequestId = 0, string Status = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return RedirectToAction("Index", "Login");
            }
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }


            Session["_Status"] = Status;

            BindDropdown(RequestId);

            BGModel objBG = new BGModel();
            if (RequestId > 0)
            {
                objBG = ObjAppDal.GetBG_BasicDetails(RequestId);
                ViewBag.UploadedAttachment = ObjAppDal.GetBG_Attachments(RequestId, objBG.UserDepartment);
                ViewBag.RequestHistory = ObjAppDal.GetRequestHistoryDetails(RequestId);
                ViewBag.BGList = ObjAppDal.GetBG_BankGuranteeLstDetails(RequestId);
            }

            objBG.RequestorName = usr.Name.ToString();
            objBG.RequestDate = DateTime.Now.ToString("dd/MM/yyyy");

            return View(objBG);
        }

        public ActionResult InitiatorView(long RequestId = 0)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return RedirectToAction("Index", "Login");
            }
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            BindDropdown(RequestId);

            BGModel objBG = new BGModel();
            if (RequestId > 0)
            {
                objBG = ObjAppDal.GetBG_BasicDetails(RequestId);
                ViewBag.UploadedAttachment = ObjAppDal.GetBG_Attachments(RequestId,"");
                ViewBag.RequestHistory = ObjAppDal.GetRequestHistoryDetails(RequestId);
                ViewBag.BGList = ObjAppDal.GetBG_BankGuranteeLstDetails(RequestId);
            }

            objBG.RequestorName = usr.Name.ToString();
            objBG.RequestDate = DateTime.Now.ToString("dd/MM/yyyy");

            return View(objBG);
        }

        public JsonResult SubmitBG(string RequestIdStr, string CustCode, string CustName, string ProjectState, string ProjSite, string LstBankDetails,
           string LstFileDetails, string Remarks, string Note)
        {
            ClsResponse objRes = new ClsResponse();
            long RequestId = 0;
            if (!string.IsNullOrEmpty(RequestIdStr))
            {
                RequestId = Convert.ToInt64(RequestIdStr);
            }

            string filepath = string.Empty;
            string combinePath = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
            if (usr == null)
            {
                return null;
            }
            DateTime RequestDate = DateTime.Now;


            long Status = 2; // Submit
            RequestId = ObjHome.SubmitBGDetails(RequestId, RequestDate, CustCode, CustName, ProjectState, ProjSite, LstBankDetails, Remarks, Note,
                         usr.Name, usr.EmailId, usr.DomainID, usr.EmpCode, Status);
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
                                long CerticateId = ObjHome.InsertBGFile(RequestId, fname,file.FileName, usr.DomainID, LstFileType, Version);
                                Version = 0;
                            }

                        }

                    }
                }
                #endregion

                #region MailSend
                //MailRequestDetailsModel _BGDetails_Mail = new MailRequestDetailsModel();
                //_BGDetails_Mail = ObjAppDal.GetMailRequestDetails(RequestId);

                NextUserDetailsModel _NxtUsr = (NextUserDetailsModel)HttpContext.Session["_NextUserDetails"];

                objmail.SendMailsForApprover(RequestId, usr.Name, usr.EmailId, _NxtUsr.NextUserName,_NxtUsr.NextUserEmail, _NxtUsr.NextUserDept, _NxtUsr.CurrentUserDept);
                #endregion
                objRes.IsSuccess = true;
                objRes.Msg = "BG Details Submitted Successfully .";
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went wrong..!";
            }
            TempData["ResultMessage"] = objRes;

            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult SaveBGDetails(string RequestIdStr, string CustCode, string CustName, string ProjectState, string ProjSite, string LstBankDetails,
            string LstFileDetails, string Remarks, string Note)
        {

            ClsResponse objRes = new ClsResponse();
            try
            {
                long RequestId = 0;
                if (!string.IsNullOrEmpty(RequestIdStr))
                {
                    RequestId = Convert.ToInt64(RequestIdStr);
                }
                string filepath = string.Empty;
                string combinePath = string.Empty;
                UserInfo usr = (UserInfo)HttpContext.Session["_UserInfo"];
                if (usr == null)
                {
                    return null;
                }
                long Status = 1; // Save
                DateTime RequestDate = DateTime.Now;

                RequestId = ObjHome.SubmitBGDetails(RequestId, RequestDate, CustCode, CustName, ProjectState, ProjSite, LstBankDetails, Remarks, Note,
                             usr.Name, usr.EmailId, usr.DomainID, usr.EmpCode, Status);
                if (RequestId > 0)
                {
                    #region FileStoreSave
                  
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    BGFileDetailsModel[] LstFileUploadSave = js.Deserialize<BGFileDetailsModel[]>(LstFileDetails);
                    filepath = ConfigurationManager.AppSettings["FileUpload"].ToString();
                    HttpFileCollectionBase filesSave = Request.Files;
                    for (int i = 0; i < LstFileUploadSave.Length; i++)
                    {
                        string LstFileType = LstFileUploadSave[i].FileType;
                        string LstFileName = LstFileUploadSave[i].FileName;

                        for (int j = 0; j < filesSave.Count; j++)
                        {
                            HttpPostedFileBase file = filesSave[j];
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
                    objRes.IsSuccess = true;
                    objRes.Msg = "BG Details Saved Successfully.";
                }
                else
                {
                    objRes.IsWarn = true;
                    objRes.Msg = "Something went wrong..!";
                }
                TempData["ResultMessage"] = objRes;
            }
            catch (Exception ex)
            {

                objRes.IsWarn = true;
                //objRes.Msg = "Something went wrong..!";
                objRes.Msg = ex.ToString();
            }
            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };


        }

        public ActionResult FillSiteLst(long stateId)
        {
            var cities = ObjHome.GetSiteList(stateId);
            return Json(cities, JsonRequestBehavior.AllowGet);
        }

        private void BindDropdown(long RequestId)
        {
            List<FileTypeModel> listFileType = new List<FileTypeModel>();
            ViewBag._BGMasterList = ObjHome.GetBGList();
            ViewBag._BUMasterList = ObjHome.GetBUList();
            ViewBag._VerticalMasterList = ObjHome.GetVerticalList();
            ViewBag._CurrencyMasterList = ObjHome.GetCurrencyList();
            ViewBag.DefaultCurrency = "INR";
            ViewBag._CompanyMasterList = ObjHome.GetCompanyList();
            ViewBag.StateList = ObjHome.GetStateList();

            listFileType.Add(new FileTypeModel() { Text = "Contract", Value = "Contract" });
            listFileType.Add(new FileTypeModel() { Text = "Term sheet", Value = "Term sheet" });
            listFileType.Add(new FileTypeModel() { Text = "LOI", Value = "LOI" });
            listFileType.Add(new FileTypeModel() { Text = "Customer Bank Details", Value = "Customer Bank Details" });
            listFileType.Add(new FileTypeModel() { Text = "BG Draft", Value = "BG Draft" });
            listFileType.Add(new FileTypeModel() { Text = "Calculations of BG", Value = "Calculations of BG" });
            listFileType.Add(new FileTypeModel() { Text = "Others", Value = "Others" });
            ViewBag.FileType = listFileType;
            ViewBag.BankListDetails = ObjAppDal.GetBankDetailsList(RequestId);
            GetComanyName();
        }

        private async Task GetComanyName()
        {
            List<CustomerCodeDetailsModel> lstCustomerCodeDetailsList = new List<CustomerCodeDetailsModel>();

            try
            {
                // ✅ Read config
                string baseUrl = ConfigurationManager.AppSettings["SAPAPIBaseUrl"];
                string username = ConfigurationManager.AppSettings["SAP_Username"];
                string password = ConfigurationManager.AppSettings["SAP_Password"];

                string API = baseUrl + "/BG/GetCustDetails";

                // ✅ TLS fix (recommended)
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // ✅ Basic Auth
                string authString = Convert.ToBase64String(
                    Encoding.ASCII.GetBytes(username + ":" + password)
                );

                // ✅ Request data
                var requestData = new
                {
                    BG_DT = ""
                };

                string jsonPayload = JsonConvert.SerializeObject(requestData);

                using (WebClient client = new WebClient())
                {
                    // ✅ Headers
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    client.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // ✅ API Call
                    string jsonResponse = client.UploadString(API, "POST", jsonPayload);

                    // ✅ Parse response
                    var jsonObj = JObject.Parse(jsonResponse);

                    var customerArray = jsonObj["Customer"]?.ToString();

                    if (!string.IsNullOrEmpty(customerArray))
                    {
                        DataTable dtCustomer =
                            JsonConvert.DeserializeObject<DataTable>(customerArray);

                        if (dtCustomer != null && dtCustomer.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtCustomer.Rows)
                            {
                                CustomerCodeDetailsModel obj = new CustomerCodeDetailsModel();

                                obj.CustomerCode = Convert.ToInt64(row["KUNNR"]);
                                obj.CustomerName = row["NAME1"]?.ToString();

                                // ✅ FIXED VARIABLE NAME HERE
                                obj.CustomerCode_CustomerName =
                                    $"{obj.CustomerCode} - {obj.CustomerName}";

                                lstCustomerCodeDetailsList.Add(obj);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }

            // ✅ Always assign
            ViewBag.CustomerCode = lstCustomerCodeDetailsList;
        }

        public ActionResult FillCustomerName(string CustomerCode)
        {
            string inputString = CustomerCode;
            string numbersOnly = ExtractNumbers(inputString);
            int UpdetedCustomercode = Convert.ToInt32(numbersOnly);
            var CompanyName = "";
            GetComanyName();
            List<CustomerCodeDetailsModel> lstCustomerDetailsList = new List<CustomerCodeDetailsModel>();
            foreach (var item in ViewBag.CustomerCode)
            {
                CustomerCodeDetailsModel objCompanyCodeDetails = new CustomerCodeDetailsModel();
                objCompanyCodeDetails.CustomerCode = item.CustomerCode;
                objCompanyCodeDetails.CustomerName = item.CustomerName;
                lstCustomerDetailsList.Add(objCompanyCodeDetails);
            }

            List<CustomerCodeDetailsModel> filteredList = lstCustomerDetailsList.Where(item => item.CustomerCode == UpdetedCustomercode).ToList();
            foreach (var item in filteredList)
            {
                CompanyName = item.CustomerName;
            }
            return Json(CompanyName, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteUploadDocument(long DocId, string FileName)
        {
            string filepath = ConfigurationManager.AppSettings["FileUpload"].ToString();

            var result = ObjHome.DeleteUploadedFile(DocId);
            if (result > 0)
            {
                if (System.IO.File.Exists(Path.Combine(filepath, FileName)))
                {
                  System.IO.File.Delete(Path.Combine(filepath, FileName));
                }
               
            }

            return new JsonResult { Data = result, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public JsonResult GetUploadDocumentForDownload(long RequestId = 0)
        {

            try
            {
                var result = ObjAppDal.GetBG_Attachments(RequestId, "");
                return new JsonResult { Data = result, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            catch (Exception ex)
            {
                return new JsonResult { Data = null, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
        }

        static string ExtractNumbers(string input)
        {
            string pattern = @"\D";
            string numbersOnly = Regex.Replace(input, pattern, "");

            return numbersOnly;
        }
    }
}