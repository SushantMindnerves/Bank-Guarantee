using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace BG.DAL
{
    public class SQLSERVER_HELPER
    {
        private static string connString = ConfigurationManager.ConnectionStrings["BGConnStr"].ConnectionString;
        private static string stagingConnString = ConfigurationManager.ConnectionStrings["BGSAPConn"].ConnectionString;

        #region Call Stored Procedure
        public static int CallStoredProcedure(string SPName, Dictionary<string, object> parameters)
        {
            var rowsAffected = 0;
            try
            {
                using (var sqlConn = new SqlConnection(connString))
                {
                    sqlConn.Open();
                    using (var sqlCmd = new SqlCommand(SPName, sqlConn))
                    {
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            foreach (var item in parameters)
                            {
                                sqlCmd.Parameters.AddWithValue(item.Key, item.Value);
                            }
                        }

                        rowsAffected = sqlCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                rowsAffected = 0;
            }
            return rowsAffected;
        }
        #endregion

        #region GetData from StoredProcedure with Parameters
        public static DataSet GetData(string SPName, Dictionary<string, object> parameters)
        {
            DataSet dsData = null;
            try
            {
                using (var sqlConn = new SqlConnection(connString))
                {
                    sqlConn.Open();
                    using (var sqlCmd = new SqlCommand(SPName, sqlConn))
                    {
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                            {
                                sqlCmd.Parameters.AddWithValue(p.Key, p.Value);
                            }
                        }

                        using (var sqlDa = new SqlDataAdapter(sqlCmd))
                        {
                            dsData = new DataSet();
                            sqlDa.Fill(dsData);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw (e);
            }

            return dsData;
        }

        public static DataSet GetSAPDBData(string SPName, Dictionary<string, object> parameters)
        {
            DataSet dsData = null;
            try
            {
                using (var sqlConn = new SqlConnection(stagingConnString))
                {
                    sqlConn.Open();
                    using (var sqlCmd = new SqlCommand(SPName, sqlConn))
                    {
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                            {
                                sqlCmd.Parameters.AddWithValue(p.Key, p.Value);
                            }
                        }

                        using (var sqlDa = new SqlDataAdapter(sqlCmd))
                        {
                            dsData = new DataSet();
                            sqlDa.Fill(dsData);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw (e);
            }

            return dsData;
        }
    }
}
#endregion
