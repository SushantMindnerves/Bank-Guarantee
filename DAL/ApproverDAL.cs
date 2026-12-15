using BG.Models;
using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using System.Web.Mvc;
using System.Reflection.Emit;
using System.Collections.Generic;

namespace BG.DAL
{
    public class ApproverDAL
    {

        DBConnection BGConn = null;
        SAPDBConnection objSAPDb = null;

        HomeDAL objHomeDal = new HomeDAL();
        NextUserDetailsModel _nextUser = new NextUserDetailsModel();
        public ApproverDAL()
        {
            BGConn = new DBConnection();
            objSAPDb = new SAPDBConnection();
        }

        //Approver

        public BGModel GetBG_BasicDetails(long RequestId)
        {
            BGModel _Request = new BGModel();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_BankGuranteeBasicDetails", Input);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                _Request.RequestId = Convert.ToInt64(dr["RequestId"].ToString());
                _Request.StatusId = Convert.ToInt16(dr["StatusId"].ToString());
                _Request.RequestDate = dr["RequestDate"].ToString();
                _Request.RequestorName = dr["RequesterName"].ToString();
                _Request.CustomerCode = dr["CustomerCode"].ToString();
                _Request.CustomerName = dr["CustomerName"].ToString();
                _Request.ProjectState = dr["ProjectState"].ToString();
                _Request.ProjectSite = dr["ProjectSite"].ToString();
                _Request.ProjectStateId = dr["ProjectStateId"].ToString();
                _Request.ProjectSiteId = dr["ProjectSiteId"].ToString();
                _Request.BGSoftwareNo =  dr["BGSoftwareNo"].ToString();
                _Request.InitiatorNote = dr["InitiatorNote"].ToString();
                _Request.InitiatorRemarks = dr["InitiatorRemarks"].ToString();
                _Request.UserDepartment = dr["UserDepartment"].ToString();


            }
            return _Request;
        }
        public List<BGFileDetailsModel> GetBG_Attachments(long RequestId,string UserDept)
        {
            List<BGFileDetailsModel> _attachments = new List<BGFileDetailsModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId },
                    new SqlParameter() {ParameterName = "@UserDept", SqlDbType = SqlDbType.VarChar, Value= UserDept }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_AttachmentsDetails", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BGFileDetailsModel _attach = new BGFileDetailsModel();
                    _attach.FileId = Convert.ToInt64(dr["FileId"]);
                    _attach.FileName = dr["FileName"].ToString();
                    _attach.FileType = dr["FileType"].ToString();
                    _attach.CreatedBy = dr["CreatedBy"].ToString();
                    _attach.CreatedOn = dr["CreatedOn"].ToString();
                    _attachments.Add(_attach);
                }
            }
            return _attachments;
        }
        public List<BGListModel> GetBG_BankGuranteeLstDetails(long RequestId)
        {
            List<BGListModel> _LstBGDetails = new List<BGListModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_BankGuaranteeLstDetails", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BGListModel _attach = new BGListModel();
                    _attach.BankId = Convert.ToInt64(dr["BankId"]);
                    _attach.BGType = dr["BgType"].ToString();
                    _attach.SBU = dr["SBU"].ToString();
                    _attach.Vertical = dr["Vertical"].ToString();

                    _attach.BenName = dr["BenName"].ToString();
                    _attach.CompCode_Name = dr["CompCode_Name"].ToString();
                    _attach.BGAmount = dr["BGAmount"].ToString();
                    _attach.BGCurrency = dr["BGCurrency"].ToString();
                    _attach.ExRate = dr["ExRate"].ToString();
                    _attach.ConValue = dr["ConValue"].ToString();
                    _attach.ExpiryDate = dr["ExpiryDate"].ToString();
                    _attach.ValidityDate = dr["ValidityDate"].ToString();
                    _attach.PurposeOfBG = dr["PurposeOfBG"].ToString();
                    _attach.BGRelease = dr["BGRelease"].ToString();
                    _attach.CreatedOn = dr["CreatedOn"].ToString();
                    _LstBGDetails.Add(_attach);
                }
            }
            return _LstBGDetails;
        }

        public List<RequestHistory> GetRequestHistoryDetails(long RequestId)
        {
            List<RequestHistory> TicketHistory = new List<RequestHistory>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.NVarChar, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_RequestHistory", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    RequestHistory objTicket = new RequestHistory();
                    objTicket.ActivityId = Convert.ToInt32(dr["ActivityId"]);
                    objTicket.Remarks = dr["Remarks"].ToString();
                    objTicket.Note = dr["Note"].ToString();
                    objTicket.NextDepartment = dr["NextDepartment"].ToString();
                    objTicket.NextApproverLevel = Convert.ToInt32(dr["NextApproverLevel"]);
                    objTicket.ActionTakenOn = Convert.ToDateTime(dr["CreatedOn"]);
                    objTicket.ActionTakenBy = dr["EmpName"].ToString();
                    objTicket.EmpName = dr["EmpName"].ToString();
                    objTicket.EmpCode = dr["EmpCode"].ToString();
                    objTicket.EmpDomain = dr["DomainId"].ToString();
                    objTicket.EmpEmail = dr["Email"].ToString();
                    objTicket.CurrUserApproverRole = dr["CurrUserApproverRole"].ToString();
                    objTicket.StatusName = dr["StatusName"].ToString();
                    TicketHistory.Add(objTicket);
                }
            }
            return TicketHistory;
        }


        public long SubmitApproverDetails(long RequestId, string Remarks, string Note, string CurrUserName, string CurrUserEmailId,
            string CurrUserDomainID, string CurrUserEmpCode, string JsonBankAccountDetails_CF1, string JsonBankAccountDetails_CF2, string JsonBGDetails_CF1_CF2)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTransApprover = conn.BeginTransaction();

            long ConvValueTotal = 0;
            string NextUserDept = string.Empty;
            string NextUserName = string.Empty;
            string NextUserEmail = string.Empty;
            string NextUserDomain = string.Empty;
            string NextApproverLevel = string.Empty;
            long Status = 6; // Submit
            long SubType = 0;
            string CurrentApproverRole = string.Empty;
            string CurrentApproverLevel = string.Empty;

            string InitiatorEmpCode = string.Empty;

            List<ApproverModel> objApproverDetails = new List<ApproverModel>();
            List<RequestHistory> objRequestHistory = new List<RequestHistory>();
            List<RequestHistory> objCreatedUser = new List<RequestHistory>();
            

            try
            {

                #region NextAppr
                objRequestHistory = GetLastApproverRequestHistoryDetails(RequestId);
                if (objRequestHistory[0].NextDepartment == "CFO" && objRequestHistory[0].NextApproverLevel == 1) //CFO
                {
                    CurrentApproverRole = "CFO";
                    CurrentApproverLevel = "1";
                    NextUserDept = "Legal";
                    NextApproverLevel = "2";

                    objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());

                    NextUserName = objApproverDetails[0].ApproverName.ToString();
                    NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    NextUserDomain = objApproverDetails[0].DomainId.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Legal" && objRequestHistory[0].NextApproverLevel == 2) // Legal
                {
                    CurrentApproverRole = "Legal";
                    CurrentApproverLevel = "2";
                    NextUserDept = "Initiator Head";
                    NextApproverLevel = "3";

                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    objCreatedUser = GetRequestHistoryDetails(RequestId);
                    var Req_Details = objCreatedUser.LastOrDefault();

                    InitiatorEmpCode = Req_Details.EmpCode;
                    objApproverDetails = objHomeDal.getRmDetails(InitiatorEmpCode); //RM Details

                    if (objApproverDetails.Count > 0)
                    {
                        NextUserName = objApproverDetails[0].ApproverName.ToString();
                        NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                        NextUserDomain = objApproverDetails[0].DomainId.ToString();
                    }
                    else
                    {
                        NextUserName = "";
                        NextUserEmail = "";
                        NextUserDomain = "";
                    }
                }
                else if (objRequestHistory[0].NextDepartment == "Initiator Head" && objRequestHistory[0].NextApproverLevel == 3)
                {
                    CurrentApproverRole = "Initiator Head";
                    CurrentApproverLevel = "3";
                    NextUserDept = "Controller";
                    NextApproverLevel = "4";


                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    #region SBULogic
                    List<Dictionary<string, string>> MST_BGDetails1 = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(JsonBGDetails_CF1_CF2);
                    string sbuValue = MST_BGDetails1[0]["SBU"];

                    if (sbuValue != null)
                    {

                        if (sbuValue == "WTG-Sales")
                        {
                            SubType = 1;
                        }
                        else if (sbuValue == "WTG-SCM")
                        {
                            SubType = 2;
                        }
                        else if (sbuValue == "WTG-Project")
                        {
                            SubType = 3;
                        }
                        else if (sbuValue == "WTG-Development")
                        {
                            SubType = 4;
                        }
                        else if (sbuValue == "India OMS")
                        {
                            SubType = 5;
                        }
                        else if (sbuValue == "SE Forge")
                        {
                            SubType = 6;
                        }
                        else if (sbuValue == "Corporate")
                        {
                            SubType = 7;
                        }

                    }
                    #endregion

                    //NextUserName = "Team";
                    //NextUserEmail = objHomeDal.GetApproverMailId_Controller(NextUserDept.ToString(), SubType);
                    //NextUserDomain = "Controller";
                    NextUserName = "Team";
                    NextUserEmail = objHomeDal.GetApproverMailId(NextUserDept.ToString());
                    NextUserDomain = "Controller";
                }
                else if (objRequestHistory[0].NextDepartment == "Controller" && objRequestHistory[0].NextApproverLevel == 4)
                {

                    CurrentApproverRole = "Controller";
                    CurrentApproverLevel = "4";
                    NextUserDept = "Corporate Finance - Initial";
                    NextApproverLevel = "5";

                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    NextUserName = "Team";
                    NextUserEmail = objHomeDal.GetApproverMailId(NextUserDept.ToString());
                    NextUserDomain = "Corporate Finance - Initial";
                }
                else if (objRequestHistory[0].NextDepartment == "Corporate Finance - Initial" && objRequestHistory[0].NextApproverLevel == 5)
                {
                    CurrentApproverRole = "Corporate Finance - Initial";
                    CurrentApproverLevel = "5";
                    NextUserDept = "Treasury";
                    NextApproverLevel = "6";

                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    NextUserName = "Team";
                    NextUserEmail = objHomeDal.GetApproverMailId(NextUserDept.ToString());
                    NextUserDomain = "Treasury";
                }
                else if (objRequestHistory[0].NextDepartment == "Treasury" && objRequestHistory[0].NextApproverLevel == 6)
                {
                    CurrentApproverRole = "Treasury";
                    CurrentApproverLevel = "6";
                    NextUserDept = "Corporate Finance - Final";
                    NextApproverLevel = "7";

                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    NextUserName = "Team";
                    NextUserEmail = objHomeDal.GetApproverMailId(NextUserDept.ToString());
                    NextUserDomain = "Corporate Finance - Final";
                }
                else if (objRequestHistory[0].NextDepartment == "Corporate Finance - Final" && objRequestHistory[0].NextApproverLevel == 7)
                {
                    CurrentApproverRole = "Corporate Finance - Final";
                    CurrentApproverLevel = "7";
                    Status = 3; //Case Closed

                    NextUserName = "";
                    NextUserEmail = "";
                    NextUserDomain = "";
                }
                #endregion

                if (objRequestHistory[0].NextDepartment == "Legal" && objRequestHistory[0].NextApproverLevel == 2) // Legal
                {
                    NextUserDomain = NextUserDomain.ToString();
                }
                else
                {
                    NextUserDomain = NextUserDept;
                }

                    #region StoreNextDeptSession
                System.Web.HttpContext.Current.Session["NextUserName"] = _nextUser.NextUserName = NextUserName;
                System.Web.HttpContext.Current.Session["NextUserEmail"] = _nextUser.NextUserEmail = NextUserEmail;
                System.Web.HttpContext.Current.Session["NextUserDomain"] = _nextUser.NextUserDomain = NextUserDomain;
                System.Web.HttpContext.Current.Session["NextUserDept"] = _nextUser.NextUserDept = NextUserDept;
                System.Web.HttpContext.Current.Session["CurrentUserDept"] = _nextUser.CurrentUserDept = CurrentApproverRole;
                System.Web.HttpContext.Current.Session["_NextUserDetails"] = _nextUser;
                #endregion

                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                     new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value= Status},
                     new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = CurrUserName},
                     new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = CurrUserEmailId},
                     new SqlParameter() {ParameterName = "@CurrUserDomainID", SqlDbType =SqlDbType.NVarChar, Value = CurrUserDomainID },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.NVarChar, Value = CurrUserEmpCode },
                    new SqlParameter() { ParameterName = "@CurrUserApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  CurrentApproverLevel},
                    new SqlParameter() {ParameterName = "@CurrUserApproverRole", SqlDbType =SqlDbType.NVarChar, Value = CurrentApproverRole},
                    
                    new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDomain},
                    new SqlParameter() {ParameterName = "@NextUserDept", SqlDbType =SqlDbType.NVarChar, Value = NextUserDept},
                    new SqlParameter() {ParameterName = "@NextApproverLevel", SqlDbType =SqlDbType.NVarChar, Value = NextApproverLevel},
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = Remarks },
                    new SqlParameter() {ParameterName = "@SubType", SqlDbType =SqlDbType.BigInt, Value = SubType },
                    new SqlParameter() {ParameterName = "@Note", SqlDbType =SqlDbType.NVarChar, Value = Note },
                };
                RequestId = BGConn.ExecuteScalar(conn, sqlTransApprover, "Usp_InsUpd_BG_ManageRequest", param_ManageRequest);

                //Insert Bank Account Details// CF1
                if (objRequestHistory[0].NextDepartment == "Corporate Finance - Initial" && objRequestHistory[0].NextApproverLevel == 5)
                {
                    //BG Details
                    if (JsonBGDetails_CF1_CF2 != "")
                    {
                        List<SqlParameter> param_BGDetailsCF1CF2 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@JsonBGDetails_CF1_CF2", SqlDbType =SqlDbType.NVarChar, Value= JsonBGDetails_CF1_CF2},
                        };
                        int icount = Convert.ToInt32(BGConn.ExecuteScalar(conn, sqlTransApprover, "Usp_Update_BG_BGDetailsCF1_CF2", param_BGDetailsCF1CF2));

                    }

                    if (JsonBankAccountDetails_CF1 != "")
                    {
                        List<SqlParameter> remparam_BGDetails = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId},
                            new SqlParameter() {ParameterName = "@JsonBankAccountDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonBankAccountDetails_CF1},
                        };
                        int icount = Convert.ToInt32(BGConn.ExecuteScalar(conn, sqlTransApprover, "Usp_InsUpd_BG_BankAccountDetails", remparam_BGDetails));

                    }
                }

                //Insert Bank Account Details// CF2
                if (objRequestHistory[0].NextDepartment == "Corporate Finance - Final" && objRequestHistory[0].NextApproverLevel == 7)
                {
                    //BG Details
                    if (JsonBGDetails_CF1_CF2 != "")
                    {
                        List<SqlParameter> param_BGDetailsCF1CF2 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@JsonBGDetails_CF1_CF2", SqlDbType =SqlDbType.NVarChar, Value= JsonBGDetails_CF1_CF2},
                        };
                        int icount = Convert.ToInt32(BGConn.ExecuteScalar(conn, sqlTransApprover, "Usp_Update_BG_BGDetailsCF1_CF2", param_BGDetailsCF1CF2));

                    }

                    if (JsonBankAccountDetails_CF2 != "")
                    {
                        List<SqlParameter> remparam_BGDetails = new List<SqlParameter>()
                            {
                            //new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId},
                            new SqlParameter() {ParameterName = "@JsonBankAccountDetailsCF2", SqlDbType =SqlDbType.NVarChar, Value= JsonBankAccountDetails_CF2},
                        };
                        int icount = Convert.ToInt32(BGConn.ExecuteScalar(conn, sqlTransApprover, "Usp_Update_BG_BankAccDetailsCF2", remparam_BGDetails));

                    }
                }

                sqlTransApprover.Commit();
                return RequestId;
            }
            catch (Exception ex)
            {
                sqlTransApprover.Rollback();
                return RequestId = 0;
            }

        }

        public long QueryToInitiator(long RequestId, string Remarks, string Note, string CurrUserName, string CurrUserEmailId, string CurrUserDomainID, string CurrUserEmpCode)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTransQuery = conn.BeginTransaction();

            string NextUserDept = string.Empty;
            string NextUserName = string.Empty;
            string NextUserEmail = string.Empty;
            string NextUserDomain = string.Empty;
            string NextApproverLevel = string.Empty;
            long Status = 4; // Submit
            string CurrentApproverRole = string.Empty; ;
            string CurrentApproverLevel = string.Empty; ;
            List<RequestHistory> objRequestHistory = new List<RequestHistory>();
            try
            {
                NextApproverLevel = "0";
                NextUserDept = "Initiator";
                objRequestHistory = GetRequestHistoryDetails(RequestId);
                var RequestorDetails = objRequestHistory.LastOrDefault();

                if (objRequestHistory[0].NextDepartment == "CFO" && objRequestHistory[0].NextApproverLevel == 1) //CFO
                {
                    CurrentApproverRole = "CFO";
                    CurrentApproverLevel = "1";
                    //objApproverDetails = objHomeDal.getApproverDetails(NextUserDept.ToString());

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Legal" && objRequestHistory[0].NextApproverLevel == 2) // Legal
                {
                    CurrentApproverRole = "Legal";
                    CurrentApproverLevel = "2";

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Initiator Head" && objRequestHistory[0].NextApproverLevel == 3)
                {
                    CurrentApproverRole = "Initiator Head";
                    CurrentApproverLevel = "3";

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Controller" && objRequestHistory[0].NextApproverLevel == 4)
                {

                    CurrentApproverRole = "Controller";
                    CurrentApproverLevel = "4";


                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Corporate Finance - Initial" && objRequestHistory[0].NextApproverLevel == 5)
                {
                    CurrentApproverRole = "Corporate Finance - Initial";
                    CurrentApproverLevel = "5";

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Treasury" && objRequestHistory[0].NextApproverLevel == 6)
                {
                    CurrentApproverRole = "Treasury";
                    CurrentApproverLevel = "6";

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }
                else if (objRequestHistory[0].NextDepartment == "Corporate Finance - Final" && objRequestHistory[0].NextApproverLevel == 7)
                {
                    CurrentApproverRole = "Corporate Finance - Final";
                    CurrentApproverLevel = "7";
                    Status = 3; //Case Closed

                    NextUserName = RequestorDetails.EmpName.ToString();
                    NextUserEmail = RequestorDetails.EmpEmail.ToString();
                    NextUserDomain = RequestorDetails.EmpDomain.ToString();
                }

                #region StoreNextDeptSession
                System.Web.HttpContext.Current.Session["NextUserName"] = _nextUser.NextUserName = NextUserName;
                System.Web.HttpContext.Current.Session["NextUserEmail"] = _nextUser.NextUserEmail = NextUserEmail;
                System.Web.HttpContext.Current.Session["NextUserDomain"] = _nextUser.NextUserDomain = NextUserDomain;
                System.Web.HttpContext.Current.Session["NextUserDept"] = _nextUser.NextUserDept = NextUserDept;
                System.Web.HttpContext.Current.Session["CurrentUserDept"] = _nextUser.CurrentUserDept = CurrentApproverRole;
                System.Web.HttpContext.Current.Session["_NextUserDetails"] = _nextUser;
                #endregion


                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                     new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value= Status},
                     new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = CurrUserName},
                     new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = CurrUserEmailId},
                     new SqlParameter() {ParameterName = "@CurrUserDomainID", SqlDbType =SqlDbType.NVarChar, Value = CurrUserDomainID },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.NVarChar, Value = CurrUserEmpCode },
                    new SqlParameter() { ParameterName = "@CurrUserApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  CurrentApproverLevel},
                    new SqlParameter() {ParameterName = "@CurrUserApproverRole", SqlDbType =SqlDbType.NVarChar, Value = CurrentApproverRole},
                    new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDomain},
                    new SqlParameter() {ParameterName = "@NextUserDept", SqlDbType =SqlDbType.NVarChar, Value = NextUserDept},
                    new SqlParameter() {ParameterName = "@NextApproverLevel", SqlDbType =SqlDbType.NVarChar, Value = NextApproverLevel},
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = Remarks },
                    new SqlParameter() {ParameterName = "@Note", SqlDbType =SqlDbType.NVarChar, Value = Note },
                };
                RequestId = BGConn.ExecuteScalar(conn, sqlTransQuery, "Usp_InsUpd_BG_ManageRequest", param_ManageRequest);


                sqlTransQuery.Commit();
                return RequestId;
            }
            catch (Exception ex)
            {
                sqlTransQuery.Rollback();
                return RequestId = 0;
            }

        }
        public List<RequestHistory> GetLastApproverRequestHistoryDetails(long RequestId)
        {
            List<RequestHistory> TicketHistory = new List<RequestHistory>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.NVarChar, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_LastApproverHistoryDetails", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    RequestHistory objTicket = new RequestHistory();
                    objTicket.Remarks = dr["Remarks"].ToString();
                    objTicket.Note = dr["Note"].ToString();
                    objTicket.NextDepartment = dr["NextDepartment"].ToString();
                    objTicket.NextApproverLevel = Convert.ToInt32(dr["NextApproverLevel"]);
                    objTicket.ActionTakenOn = Convert.ToDateTime(dr["CreatedOn"]);
                    objTicket.ActionTakenBy = dr["EmpName"].ToString();
                    TicketHistory.Add(objTicket);
                }
            }
            return TicketHistory;
        }
        
        public List<BankDetailsListModel> GetBankDetailsList(long RequestId)
        {
            List<BankDetailsListModel> _LstBankDetails = new List<BankDetailsListModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("[USP_GET_BG_BankDetailsList]", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BankDetailsListModel _attach = new BankDetailsListModel();
                    _attach.BankAccountId = Convert.ToInt64(dr["BankAccountId"]);
                    _attach.RequestId = Convert.ToInt64(dr["RequestId"]);
                    _attach.BGAmount = Convert.ToDecimal(dr["BGAmount"]);
                    _attach.ConValueInINR = Convert.ToDecimal(dr["ConValueInINR"]);
                    _attach.CommisionAmount = Convert.ToDecimal(dr["CommisionAmount"]);
                    _attach.BankName = dr["BankName"].ToString();
                    _attach.BranchName = dr["BranchName"].ToString();
                    _attach.AcountNumber = dr["AcountNumber"].ToString();
                    _attach.IFSC = dr["IFSC"].ToString();

                    _attach.BGNo = dr["BGNo"].ToString();
                    _attach.IssueDate = dr["IssueDate"].ToString();
                    _attach.ActualBGCommisionAmount = dr["ActualBGCommisionAmount"].ToString();
                    _attach.ExpiryDate = dr["ExpiryDate"].ToString();
                    _attach.ClaimDate = dr["ClaimDate"].ToString();

                    _attach.Limit = dr["Limit"].ToString();
                    _attach.GST = dr["GST"].ToString();
                    _attach.TotalCommAmount = dr["TotalCommAmount"].ToString();

                    _LstBankDetails.Add(_attach);
                }
            }
            return _LstBankDetails;
        }

        public List<BankDetailsModel> GetBankDetails(string co_code)
        {
            List<BankDetailsModel> _LstBankDetails = new List<BankDetailsModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
               new SqlParameter() {ParameterName = "@Co_code", SqlDbType = SqlDbType.NChar, Value= co_code }
       };
            DataTable dt = BGConn.ExecuteReader("[USP_GET_BG_BankDetails_New]", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BankDetailsModel _attach = new BankDetailsModel();
                    _attach.BankName = dr["BankName"].ToString();
                    _attach.Bank_Id = Convert.ToInt64(dr["Bank_Id"]);
                    _attach.co_code = dr["co_code"].ToString(); ;
                    _LstBankDetails.Add(_attach);
                }
            }
            return _LstBankDetails;
        }

        public List<BranchDetailsModel> GetBranchDetails(long BankId ,string CompanyCode)
        {
            List<BranchDetailsModel> _LstBranchDetails = new List<BranchDetailsModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
               new SqlParameter() {ParameterName = "@Bank_Id", SqlDbType = SqlDbType.BigInt, Value= BankId },
               new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= CompanyCode }
       };
            DataTable dt = BGConn.ExecuteReader("[USP_GET_BG_BranchDetails]", Input);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BranchDetailsModel objBranch = new BranchDetailsModel();
                    objBranch.Branch_Id = Convert.ToInt32(dr["Branch_Id"]);
                    objBranch.Bank_Id = Convert.ToInt32(dr["Bank_Id"]);
                    objBranch.BranchName = dr["BranchName"].ToString();
                    //objBranch.IFSCCode = dr["IFSCCode"].ToString();
                    _LstBranchDetails.Add(objBranch);
                }

            }
            return _LstBranchDetails;
        }
        public List<AccountDetailsModel> GetAccountDetails(long BranchId,string CompanyCode)
        {
            List<AccountDetailsModel> _LstAccountDetails = new List<AccountDetailsModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
               new SqlParameter() {ParameterName = "@Branch_Id", SqlDbType = SqlDbType.BigInt, Value= BranchId },
               new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.VarChar, Value= CompanyCode }
       };
            DataTable dt = BGConn.ExecuteReader("[USP_GET_BG_AccountDetails]", Input);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    AccountDetailsModel objAccount = new AccountDetailsModel();
                    objAccount.Branch_Id = Convert.ToInt32(dr["Branch_Id"]);
                    objAccount.Account_Id = Convert.ToInt32(dr["Account_Id"]);
                    objAccount.Account_Number = dr["Account_Number"].ToString();
                    objAccount.IFSCCode = dr["IFSCCode"].ToString();
                    _LstAccountDetails.Add(objAccount);
                }

            }
            return _LstAccountDetails;
        }

        public DataTable GetMailTemplates(long Status, string NXTUserDept)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value= Status },
                    new SqlParameter() {ParameterName = "@NXTUserDept", SqlDbType = SqlDbType.VarChar, Value= NXTUserDept }
            };
            return BGConn.ExecuteReader("USP_GET_BG_MailTemplate", Input);
        }

        public MailRequestDetailsModel GetMailRequestDetails(long RequestId)
        {
            MailRequestDetailsModel _Request = new MailRequestDetailsModel();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_MailBasicDetails", Input);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                _Request.RequestId = Convert.ToInt64(dr["RequestId"].ToString());
                _Request.StatusId = Convert.ToInt16(dr["StatusId"].ToString());
                _Request.RequestDate = dr["RequestDate"].ToString();
                _Request.RequestorName = dr["RequesterName"].ToString();
                _Request.CustomerName = dr["CustomerName"].ToString();
                _Request.ProjectState = dr["ProjectState"].ToString();
                _Request.ProjectSite = dr["ProjectSite"].ToString();
                _Request.BGSoftwareNo =  dr["BGSoftwareNo"].ToString();
                _Request.TypeOfBG = dr["BgType"].ToString();
                _Request.BGAmount =Convert.ToDecimal( dr["BGAmount"]);
                _Request.BGCurrency = dr["BGCurrency"].ToString();
                _Request.ExpiryDate = dr["ExpiryDate"].ToString();
                _Request.ClaimDate = dr["ValidityDate"].ToString();

                _Request.CompanyName = dr["CompCode_Name"].ToString();
                _Request.PurposeOfBG = dr["PurposeOfBG"].ToString();
                _Request.BGRelease = dr["BGRelease"].ToString();
                
            }
            return _Request;
        }
        public List< MailRequestBankDetailsModel> GetMailRequestBankDetails(long RequestId)
        {
            List<MailRequestBankDetailsModel> _LstBankDetails = new List<MailRequestBankDetailsModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId }
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_BG_MailBankDetails", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    MailRequestBankDetailsModel _BankDetails = new MailRequestBankDetailsModel();
                    _BankDetails.RequestId = Convert.ToInt64(dr["RequestId"].ToString());
                    _BankDetails.BGAmount = Convert.ToDecimal(dr["BGAmount"]);
                    _BankDetails.Limit = dr["Limit"].ToString();
                    _BankDetails.BGCurrency = dr["Currency"].ToString();
                    _BankDetails.BankName = dr["BankName"].ToString();
                    _BankDetails.BranchName = dr["BranchName"].ToString();
                    _BankDetails.AcountNumber = dr["AcountNumber"].ToString();
                    _BankDetails.IFSC = dr["IFSC"].ToString();
                    _BankDetails.GST = dr["GST"].ToString();
                    _BankDetails.CommisionAmount = Convert.ToDecimal(dr["CommisionAmount"].ToString());
                    _BankDetails.TotalCommAmount = Convert.ToDecimal(dr["TotalCommAmount"].ToString());

                    _BankDetails.BGNo = dr["BGNo"].ToString();
                    _BankDetails.IssueDate = dr["IssueDate"].ToString();
                    _BankDetails.ActualBGCommisionAmount = dr["ActualBGCommisionAmount"].ToString();
                    _BankDetails.ExpiryDate = dr["ExpiryDate"].ToString();
                    _BankDetails.ClaimDate = dr["ClaimDate"].ToString();
                    _BankDetails.BeneficiaryName = dr["BenName"].ToString();
                    _LstBankDetails.Add(_BankDetails);
                }
            }
            return _LstBankDetails;
        }

        public List<MSTLimit> GetLimitDetails()
        {
            List<MSTLimit> _LstLmtDetails = new List<MSTLimit>();
            
            DataTable dt = BGConn.ExecuteReader("[USP_GET_BG_MSTLimit]");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    MSTLimit _Limit = new MSTLimit();
                    _Limit.Name = dr["Name"].ToString();
                    _Limit.Id = Convert.ToInt64(dr["Id"]);
                    _LstLmtDetails.Add(_Limit);
                }
            }
            return _LstLmtDetails;
        }

        public DataTable GetEmailIdDeptWise(string DeptName)
        {
            List<SqlParameter> lstparamDept = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DeptName", SqlDbType=SqlDbType.VarChar, Value = DeptName },
            };
            return BGConn.ExecuteReader("USP_GET_BG_EmailIdDeptWise", lstparamDept);
        }
        public DataTable GetFileDetails_CF2(string SendFileType,long RequestId)
        {
            List<SqlParameter> lstFile = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value = RequestId },
                new SqlParameter { ParameterName="@SendFileType", SqlDbType=SqlDbType.VarChar, Value = SendFileType },
            };
            return BGConn.ExecuteReader("USP_GET_BG_FileDetails_CF2", lstFile);
        }
    }
}