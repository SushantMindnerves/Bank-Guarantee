using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace BG.DAL
{
    public class SAPDBConnection
    {
        private readonly string ConnStr;
        public SAPDBConnection()
        {
            ConnStr = ConfigurationManager.ConnectionStrings["BGSAPConn"].ToString();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        public DataSet ExecuteReaderDataSet(string SP_Name, List<SqlParameter> _param = null)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);

                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }

        public DataTable ExecuteReader(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public long ExecuteScalar(string SpName, List<SqlParameter> _param = null)
        {
            long res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = Convert.ToInt64(cmd.ExecuteScalar());
                conn.Close();
            }
            return res;
        }

        public int ExecuteNonQuery(string SpName, List<SqlParameter> _param = null)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }
    }
}