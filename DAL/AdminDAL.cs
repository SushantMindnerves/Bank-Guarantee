using BG.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.DAL
{
    public class AdminDAL
    {
        DBConnection BGConn = null;
        SAPDBConnection objSAPDb = null;
        public AdminDAL()
        {
            BGConn = new DBConnection();
            objSAPDb = new SAPDBConnection();
        }

        public List<AdminModel> GetApproverList()
        {
            List<AdminModel> _AppList = new List<AdminModel>();
            //List<SqlParameter> Input = new List<SqlParameter>() {
            //        new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= DomainId }
            //};
            DataTable dt = BGConn.ExecuteReader("Usp_Get_Adm_ApproverList");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    AdminModel objApprover = new AdminModel();
                    objApprover.ApproverId = Convert.ToInt32(dr["ApproverId"]);
                    objApprover.DeptId = Convert.ToInt32(dr["DeptId"].ToString());
                    objApprover.DeptName = dr["DeptName"].ToString();
                    objApprover.ApproverName = dr["ApproverName"].ToString();
                    objApprover.ApproverDomain = dr["ApproverDomain"].ToString();
                    objApprover.ApproverEmail = dr["ApproverEmail"].ToString();
                    objApprover.CreatedOn = dr["CreatedOn"].ToString();
                    objApprover.CreatedBy = dr["CreatedBy"].ToString();
                    _AppList.Add(objApprover);
                }
            }
            return _AppList;
        }
        public DataTable Adm_GetEmployeeList(string EmployeeName, string SerachBy)
        {
            UserInfo usr = (UserInfo)HttpContext.Current.Session["_NDCUser"];

            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@EmployeeName", SqlDbType=SqlDbType.VarChar, Value = EmployeeName },
                new SqlParameter { ParameterName="@SerachBy", SqlDbType=SqlDbType.VarChar, Value = SerachBy },
            };
            DataTable dt = BGConn.ExecuteReader("USP_GET_Adm_EmployeeList", lstparam);
            return dt;
        }
        public JsonResult AUA_GetEmployeeDetails(string EmpCodeName)
        {
            try
            {
                string[] EmpDetails = EmpCodeName.Split('(');
                string EmpCode = EmpDetails[1].ToString();
                string EmployeeCode = EmpCode.Replace(")", string.Empty);
                AdminModel ObjIniDetails = new AdminModel();
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@EmployeeCode", SqlDbType =SqlDbType.NVarChar, Value= EmployeeCode }
                };
                var dt = BGConn.ExecuteReader("USP_NDC_Adm_GETEmployeeDetails", param);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    ObjIniDetails.ApproverName = dr["EmpName"].ToString();
                    ObjIniDetails.ApproverCode = dr["EmpCode"].ToString();
                    ObjIniDetails.ApproverDomain = dr["DomainId"].ToString();
                    ObjIniDetails.ApproverEmail = dr["EmailId"].ToString();
                }
                return new JsonResult { Data = ObjIniDetails, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            catch (Exception ex)
            {
                return new JsonResult { Data = null, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }

        }
        public List<DeptModel> GetDeptDetails()
        {
            List<DeptModel> lstRoleDetails = new List<DeptModel>();
            var dt = BGConn.ExecuteReader("Usp_Get_Adm_DeptList");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DeptModel objRole = new DeptModel();
                    objRole.DeptId = Convert.ToInt32(dr["DepartmentId"]);
                    objRole.DeptName = Convert.ToString(dr["DepartmentName"]);
                    lstRoleDetails.Add(objRole);
                }

            }
            return lstRoleDetails;
        }
        public long AdminUserAcces_InsUpd(AdminModel _AdminDetails)
        {
            long res = 0;
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {

                List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@ApproverId", SqlDbType=SqlDbType.BigInt, Value=_AdminDetails.ApproverId },
                new SqlParameter { ParameterName="@DeptId", SqlDbType=SqlDbType.BigInt, Value=_AdminDetails.DeptId },
                new SqlParameter { ParameterName="@DeptName", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.DeptName },
                new SqlParameter { ParameterName="@ApproverName", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.ApproverName },
                new SqlParameter { ParameterName="@ApproverDomain", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.ApproverDomain },
                new SqlParameter { ParameterName="@ApproverEmpCode", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.ApproverCode },
                new SqlParameter { ParameterName="@ApproverEmail", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.ApproverEmail },
                new SqlParameter { ParameterName="@ApproverLevel", SqlDbType=SqlDbType.BigInt, Value=_AdminDetails.ApproverLevel },
                 new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.CreatedBy },
                 new SqlParameter { ParameterName="@ModifiedBy", SqlDbType=SqlDbType.VarChar, Value=_AdminDetails.ModifiedBy },
                };
                res = BGConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_Adm_ApproverDetails", lstparam);
                sqlTrans.Commit();

            }
            catch (Exception ex)
            {
                res = 0;
                sqlTrans.Rollback();
            }
            return res;
        }
        public DataTable GetApproverDetails(long ApproverId)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ApproverId", SqlDbType =SqlDbType.BigInt, Value= ApproverId }
                };
            dt = BGConn.ExecuteReader("Usp_Get_Adm_ApproverDetails", param);
            return dt;
        }
        public long AdminUserAcces_Delete(long ApproverId, string ModifiedBy)
        {
            long res = 0;
            SqlConnection conn = BGConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {

                List<SqlParameter> lstparam_Del = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@ApproverId", SqlDbType=SqlDbType.BigInt, Value=ApproverId },
                 new SqlParameter { ParameterName="@ModifiedBy", SqlDbType=SqlDbType.VarChar, Value=ModifiedBy},
                 
                };
                res = BGConn.ExecuteScalar(conn, sqlTrans, "Usp_Delete_Adm_ApproverDetails", lstparam_Del);
                sqlTrans.Commit();

            }
            catch (Exception ex)
            {
                res = 0;
                sqlTrans.Rollback();
            }
            return res;
        }
    }
}