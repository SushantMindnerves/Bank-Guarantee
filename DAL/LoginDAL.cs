using BG.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using BG.DAL;

namespace BG.DAL
{
    public class LoginDAL
    {
        DBConnection objDb = null;
        SAPDBConnection objSAPDb = null;
       
        public LoginDAL()
        {
            objDb = new DBConnection();
            objSAPDb = new SAPDBConnection();
        }

        public List<UserInfo> GetUserAuthorisationBG(string emailId)
        {
            List<UserInfo> _userInfoList = new List<UserInfo>();
            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@emailId", SqlDbType=SqlDbType.NVarChar, Value=emailId }
            };

                
                var dt = objDb.ExecuteReader("[USP_GET_BG_UserData]", lstparam);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        UserInfo _userInfo = new UserInfo();
                        if (dr != null)
                        {
                            _userInfo.userId = Convert.ToInt32(dr["ID"].ToString());
                            _userInfo.RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                            _userInfo.EmpCode = dr["EmpCode"].ToString();
                            _userInfo.Name = dr["EmpName"].ToString();
                            _userInfo.EmailId = dr["EmpEmailID"].ToString();
                            _userInfo.DomainID = dr["EmpDomainId"].ToString();
                            _userInfoList.Add(_userInfo);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                
            }
            return _userInfoList;
        }
        private static DataTable GetEmployeeBasic(string empCode, string domainId, string emailId)
        {
            DataTable dataTable = null;
            var parameters = new Dictionary<string, object>();
            parameters.Add("@empCode", empCode);
            parameters.Add("@emailId", emailId);
            parameters.Add("@domainId", domainId);

            var data = SQLSERVER_HELPER.GetSAPDBData("[dbo].[GetEmployeeBasic]", parameters);

            if (data != null && data.Tables.Count > 0 && data.Tables[0] != null)
                dataTable = data.Tables[0];

            return dataTable;
        }
        public UserInfo GetEmployeeCodeAndName(string emailId)
        {
            UserInfo _userInfo = new UserInfo();
            //empCode = 0;
            //empName = string.Empty;
            try
            {
                var employeeTable = GetEmployeeBasic(string.Empty, string.Empty, emailId);

                if (employeeTable != null && employeeTable.Rows.Count > 0)
                {
                    _userInfo.EmpCode = employeeTable.Rows[0]["EmpCode"].ToString();
                    _userInfo.DomainID = employeeTable.Rows[0]["DomainId"].ToString();
                    _userInfo.Name = employeeTable.Rows[0]["EmpName"].ToString();
                }
            }
            catch (Exception e)
            {
                throw;
            }

            return _userInfo;
        }
    }
}