using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using BG.DAL;
using BG.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BG.DAL
{
    public class HomeDAL
    {
        DBConnection BGConn = null;
        SAPDBConnection objSAPDb = null;
        //NextUserDetailsModel _nextUser = new NextUserDetailsModel();
        MailConfig objmail = new MailConfig();
        public HomeDAL()
        {
            BGConn = new DBConnection();
            objSAPDb = new SAPDBConnection();
        }
        public List<MstBGModel> GetBGList()
        {
            List<MstBGModel> _BGMstList = new List<MstBGModel>();
            var data = SQLSERVER_HELPER.GetData("[dbo].[USP_GET_BG_MST_BGType]", null);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
            {
                DataTable dt = data.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    MstBGModel _BGMst = new MstBGModel();
                    _BGMst.BGId = dr.Table.Columns.Contains("BGId") ? Convert.ToInt32(dr["BGId"].ToString()) : 0;
                    _BGMst.Type = dr.Table.Columns.Contains("Type") ? dr["Type"].ToString() : null;
                    _BGMstList.Add(_BGMst);
                }
            }
            return _BGMstList;
        }
        public List<MstBUModel> GetBUList()
        {
            List<MstBUModel> _BUMstList = new List<MstBUModel>();
            var data = SQLSERVER_HELPER.GetData("[dbo].[USP_GET_BG_MST_BU]", null);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
            {
                DataTable dt = data.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    MstBUModel _BUMst = new MstBUModel();
                    _BUMst.BUId = dr.Table.Columns.Contains("BUId") ? Convert.ToInt32(dr["BUId"].ToString()) : 0;
                    _BUMst.Name = dr.Table.Columns.Contains("Name") ? dr["Name"].ToString() : null;
                    _BUMstList.Add(_BUMst);
                }
            }
            return _BUMstList;
        }
        public List<MstVerticalModel> GetVerticalList()
        {
            List<MstVerticalModel> _VertMstList = new List<MstVerticalModel>();
            var data = SQLSERVER_HELPER.GetData("[dbo].[USP_GET_BG_MST_Vertical]", null);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
            {
                DataTable dt = data.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    MstVerticalModel _VertMst = new MstVerticalModel();
                    _VertMst.VerticalId = dr.Table.Columns.Contains("VerticalId") ? Convert.ToInt32(dr["VerticalId"].ToString()) : 0;
                    _VertMst.Name = dr.Table.Columns.Contains("Name") ? dr["Name"].ToString() : null;
                    _VertMstList.Add(_VertMst);
                }
            }
            return _VertMstList;
        }
        public List<MstCurrencyModel> GetCurrencyList()
        {
            List<MstCurrencyModel> _CuurencyMstList = new List<MstCurrencyModel>();
            var data = SQLSERVER_HELPER.GetData("[dbo].[USP_GET_BG_MST_Currency]", null);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
            {
                DataTable dt = data.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    MstCurrencyModel _CurrencyMst = new MstCurrencyModel();
                    _CurrencyMst.CurrencyId = dr.Table.Columns.Contains("CurrencyId") ? Convert.ToInt32(dr["CurrencyId"].ToString()) : 0;
                    _CurrencyMst.Name = dr.Table.Columns.Contains("Name") ? dr["Name"].ToString() : null;
                    _CuurencyMstList.Add(_CurrencyMst);
                }
            }
            return _CuurencyMstList;
        }
        public List<MstCompanyModel> GetCompanyList()
        {
            List<MstCompanyModel> _CompanyMstList = new List<MstCompanyModel>();
            var data = SQLSERVER_HELPER.GetData("[dbo].[USP_GET_BG_MST_CompanyDetails]", null);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
            {
                DataTable dt = data.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    MstCompanyModel _CompanyMst = new MstCompanyModel();
                    _CompanyMst.ComapnyId = dr.Table.Columns.Contains("CurrencyId") ? Convert.ToInt32(dr["CurrencyId"].ToString()) : 0;
                    _CompanyMst.Name = dr.Table.Columns.Contains("Name") ? dr["Name"].ToString() : null;
                    _CompanyMstList.Add(_CompanyMst);
                }
            }
            return _CompanyMstList;
        }

        public List<MstStateModel> GetStateList()
        {
            List<MstStateModel> lstState = new List<MstStateModel>();

            var dt = BGConn.ExecuteReader("USP_GET_BG_MST_StateList");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    MstStateModel objState = new MstStateModel();
                    objState.Id = Convert.ToInt32(dr["Id"]);
                    objState.State = dr["State"].ToString();
                    lstState.Add(objState);
                }

            }
            return lstState;
        }
        public List<MstSiteModel> GetSiteList(long stateId)
        {
            List<MstSiteModel> lstLocation = new List<MstSiteModel>();
            List<SqlParameter> lstparam_Location = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@StateId", SqlDbType=SqlDbType.VarChar, Value=stateId },
            };

            var dt = BGConn.ExecuteReader("USP_GET_BG_MST_SiteList", lstparam_Location);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    MstSiteModel objState = new MstSiteModel();
                    objState.Id = Convert.ToInt32(dr["Id"]);
                    objState.StateId = Convert.ToInt32(dr["StateId"]);
                    objState.SiteName = dr["SiteName"].ToString();
                    lstLocation.Add(objState);
                }

            }
            return lstLocation;
        }

        public long SubmitBGDetails(long RequestId,DateTime RequestDate, string CustCode, string CustName, string ProJState, string ProjSite, string JsonBankDetails,
         string Remarks, string Note, string CurrUserName, string CurrUserEmailId, string CurrUserDomainID, string CurrUserEmpCode, long Status)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();

            //long RequestId = 0;
            decimal ConvValueTotal = 0;
            string NextUserDept = string.Empty;
            string NextUserName = string.Empty;
            string NextUserEmail = string.Empty;
            string NextUserDomain = string.Empty;
            string NextApproverLevel = string.Empty;

            
            string CurrentApproverRole = "Initiator";
            string CurrentApproverLevel = "0";
            // long Status = 2; // Submit
            List<ApproverModel> objApproverDetails = new List<ApproverModel>();
            try
            {

                dynamic objBankLst = JsonConvert.DeserializeObject(JsonBankDetails);

                if (Status > 1)
                {

                    //foreach (var item in objBankLst)
                    //{
                    //    ConvValueTotal += Convert.ToDecimal(item.ConValue);
                    //}

                    //if (ConvValueTotal >= 50000000)
                    //{

                    //    NextUserDept = "CFO";
                    //    NextApproverLevel = "1";
                    //    objApproverDetails = getApproverDetails(NextUserDept.ToString());

                    //    NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //    NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //    NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    //}
                    //else
                    //{
                        NextUserDept = "Legal";
                        NextApproverLevel = "2";

                    //objApproverDetails = getApproverDetails(NextUserDept.ToString());
                    //NextUserName = objApproverDetails[0].ApproverName.ToString();
                    //NextUserEmail = objApproverDetails[0].ApproverEmail.ToString();
                    //NextUserDomain = objApproverDetails[0].DomainId.ToString();

                    //New

                    NextUserName = "Team";
                    NextUserEmail = GetApproverMailId(NextUserDept.ToString());
                    NextUserDomain = "Legal";

                    //End

                    //}

                }
                else
                {
                    NextUserDept = CurrentApproverRole;
                    NextUserName = CurrUserName;
                }

                #region StoreNextDeptSession
                NextUserDetailsModel _nextUser = new NextUserDetailsModel();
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

                    //new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDomain},
                    new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDept},
                    new SqlParameter() {ParameterName = "@NextUserDept", SqlDbType =SqlDbType.NVarChar, Value = NextUserDept},
                    new SqlParameter() {ParameterName = "@NextApproverLevel", SqlDbType =SqlDbType.NVarChar, Value = NextApproverLevel},
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = Remarks },
                    new SqlParameter() {ParameterName = "@Note", SqlDbType =SqlDbType.NVarChar, Value = Note },
                    
                };
                RequestId = BGConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_BG_ManageRequest", param_ManageRequest);

                if (RequestId > 0)
                {

                    List<SqlParameter> params_BasDetails = new List<SqlParameter>()
                    {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId },
                    new SqlParameter() {ParameterName = "@RequestDate", SqlDbType = SqlDbType.DateTime, Value= RequestDate},
                     new SqlParameter() {ParameterName = "@RequesterName", SqlDbType =SqlDbType.NVarChar, Value = CurrUserName},
                    new SqlParameter() {ParameterName = "@CustomerCode", SqlDbType =SqlDbType.NVarChar, Value = CustCode},
                    new SqlParameter() {ParameterName = "@CustomerName", SqlDbType =SqlDbType.NVarChar, Value = CustName },
                    new SqlParameter() {ParameterName = "@ProjectState", SqlDbType =SqlDbType.NVarChar, Value = ProJState },
                    new SqlParameter() {ParameterName = "@ProjectSite", SqlDbType =SqlDbType.NVarChar, Value = ProjSite },
                      new SqlParameter() { ParameterName = "@InitiatorRemarks", SqlDbType = SqlDbType.NVarChar, Value =  Remarks},
                    new SqlParameter() {ParameterName = "@InitiatorNote", SqlDbType =SqlDbType.NVarChar, Value = Note },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value = CurrUserDomainID}
                    };
                    long BGId = BGConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_BG_BasicDetails", params_BasDetails);

                    //Insert Activity Details
                    if (JsonBankDetails != "" )
                    {
                        List<SqlParameter> remparam_BGDetails = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId},
                            new SqlParameter() {ParameterName = "@JsonBankDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonBankDetails},
                        };
                        int icount = Convert.ToInt32(BGConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_BG_BankGuaranteeDetails", remparam_BGDetails));

                    }

                }
                sqlTrans.Commit();
                return RequestId;
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                return RequestId= 0;
            }
            
        }

        public long InsertBGFile(long RequestId, string fileName, string OrignalFileName, string CreatedBy, string Type,long Version)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTransFile = conn.BeginTransaction();

            long res = 0;
            try
            {
                List<SqlParameter> lstParamInsFile = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value=RequestId },
                    new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.NVarChar, Value=fileName },
                    new SqlParameter { ParameterName="@OrignalFileName", SqlDbType=SqlDbType.NVarChar, Value=OrignalFileName },
                    new SqlParameter { ParameterName="@RequestType", SqlDbType=SqlDbType.NVarChar, Value=Type },
                    new SqlParameter { ParameterName="@Version", SqlDbType=SqlDbType.BigInt, Value=Version },
                    new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.NVarChar, Value=CreatedBy },
                };
                res = BGConn.ExecuteScalar(conn, sqlTransFile, "Usp_InsUpd_BG_FileDetails", lstParamInsFile);
                sqlTransFile.Commit();
            }
            catch (Exception ex)
            {
                sqlTransFile.Rollback();
                return res = 0;

            }
            return res;
        }

        public List<ApproverModel> getApproverDetails(string DeptName)
        {
            List<ApproverModel> _VertMstList = new List<ApproverModel>();
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DeptName", SqlDbType =SqlDbType.VarChar, Value= DeptName }
                };
            DataTable dt_Approver = BGConn.ExecuteReader("[dbo].[USP_GET_BG_NextapproverDetails]", param);

            if (dt_Approver != null && dt_Approver.Rows.Count > 0 && dt_Approver.Rows[0] != null)
            {
                
                for (int i = 0; i < dt_Approver.Rows.Count; i++)
                {
                    DataRow dr = dt_Approver.Rows[i];
                    ApproverModel _VertMst = new ApproverModel();
                    _VertMst.Id = dr.Table.Columns.Contains("ApproverId") ? Convert.ToInt32(dr["ApproverId"].ToString()) : 0;
                    _VertMst.ApproverName = dr.Table.Columns.Contains("ApproverName") ? dr["ApproverName"].ToString() : null;
                    _VertMst.ApproverEmail = dr.Table.Columns.Contains("ApproverEmail") ? dr["ApproverEmail"].ToString() : null;
                    _VertMst.DomainId = dr.Table.Columns.Contains("ApproverDomain") ? dr["ApproverDomain"].ToString() : null;
                    _VertMst.DeptName = dr.Table.Columns.Contains("DeptName") ? dr["DeptName"].ToString() : null;
                    _VertMstList.Add(_VertMst);
                }
            }
            return _VertMstList;
        }

        public List<ApproverModel> getRmDetails(string EmpCode)
        {
            List<ApproverModel> _VertMstList = new List<ApproverModel>();
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.VarChar, Value= EmpCode }
                };
            DataTable dt_Approver = BGConn.ExecuteReader("[dbo].[USP_GET_BG_RMDetails]", param);

            if (dt_Approver != null && dt_Approver.Rows.Count > 0 && dt_Approver.Rows[0] != null)
            {

                for (int i = 0; i < dt_Approver.Rows.Count; i++)
                {
                    DataRow dr = dt_Approver.Rows[i];
                    ApproverModel _VertMst = new ApproverModel();
                    //_VertMst.Id = dr.Table.Columns.Contains("ApproverId") ? Convert.ToInt32(dr["ApproverId"].ToString()) : 0;
                    _VertMst.ApproverName = dr.Table.Columns.Contains("RMName") ? dr["RMName"].ToString() : null;
                    _VertMst.ApproverEmail = dr.Table.Columns.Contains("RMEmail") ? dr["RMEmail"].ToString() : null;
                    _VertMst.DomainId = dr.Table.Columns.Contains("RMDomain") ? dr["RMDomain"].ToString() : null;
                    _VertMst.DeptName = dr.Table.Columns.Contains("RMDepartment") ? dr["RMDepartment"].ToString() : null;
                    _VertMstList.Add(_VertMst);
                }
            }
            return _VertMstList;
        }
        public long DeleteUploadedFile(long FileId)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTransFile = conn.BeginTransaction();

            long res = 0;
            try
            {
                List<SqlParameter> lstParamInsFile = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@FileId", SqlDbType=SqlDbType.BigInt, Value=FileId },
                };
                res = BGConn.ExecuteScalar(conn, sqlTransFile, "Usp_Delete_BG_UploadedFile", lstParamInsFile);
                sqlTransFile.Commit();
            }
            catch (Exception ex)
            {
                sqlTransFile.Rollback();
                return res = 0;

            }
            return res;
        }

        public long GetFileVersion(string FileName)
        {
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();

            List<SqlParameter> Param_Version = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@FileName", SqlDbType =SqlDbType.VarChar, Value= FileName }
                };
            long FileVersion= BGConn.ExecuteScalar(conn, sqlTrans, "[dbo].[Usp_Get_BG_FileVersion]", Param_Version);
            return FileVersion;
        }

        public string GetApproverMailId(string Department)
        {
            string Approver_EamilId = string.Empty;
           
            DataTable dtEmail = GetApproverEmailId(Department);
            foreach (DataRow drEmail in dtEmail.Rows)
            {
                string UserEmail = drEmail["ApproverEmail"].ToString();
                if (Approver_EamilId == "")
                {
                    Approver_EamilId = UserEmail;
                }
                else
                {
                    Approver_EamilId += "," + UserEmail;
                }
            }
            return Approver_EamilId;


        }
        

        public DataTable GetApproverEmailId(string DeptName)
        {
            List<SqlParameter> lstparamEmail = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DeptName", SqlDbType=SqlDbType.VarChar, Value = DeptName },
            };
            return BGConn.ExecuteReader("USP_GET_BG_NextapproverDetails", lstparamEmail);
        }
    }
}