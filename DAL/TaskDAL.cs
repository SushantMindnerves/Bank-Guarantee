using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using BG.DAL;
using BG.Models;

namespace BG.DAL
{
    public class TaskDAL
    {
        DBConnection BGConn = null;
        SAPDBConnection objSAPDb = null;
        public TaskDAL()
        {
            BGConn = new DBConnection();
            objSAPDb = new SAPDBConnection();
        }

        public List<TaskModel> GetRaisedTickets(string DomainId, string EmpName)
        {
            List<TaskModel> Tickets = new List<TaskModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= DomainId }
            };
            DataTable dt = BGConn.ExecuteReader("Usp_Get_RaisedTickets", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    TaskModel objTicket = new TaskModel();
                    objTicket.SrNo = Convert.ToInt32(dr["SrNo"]);
                    objTicket.RequestId = Convert.ToInt32(dr["RequestId"]);
                    objTicket.Status = dr["StatusName"].ToString();
                    objTicket.StatusId = dr["StatusId"].ToString();
                    objTicket.RequestedDate = Convert.ToDateTime(dr["RequestedDate"]);
                    objTicket.CustomerCode = (dr["CustomerCode"]).ToString();
                    objTicket.CustomerName = (dr["CustomerName"]).ToString();
                    objTicket.BGAmount = (dr["BGAmount"]).ToString();
                    //if (dr["StatusId"].ToString() == "1")
                    //{
                    //    objTicket.RequestPendingUser = EmpName;

                    //}
                    //else
                    //{
                    //    objTicket.RequestPendingUser = dr["AssigneeName"].ToString();
                    //}
                    objTicket.RequestPendingUser = dr["AssigneeName"].ToString();
                    objTicket.BGSoftNo = dr["BGSoftwareNo"].ToString();
                    objTicket.NextUserDept = dr["AssigneeDept"].ToString();
                    objTicket.NextApproverLevel = dr["AssigneeLevel"].ToString();
                    Tickets.Add(objTicket);
                }
            }
            return Tickets;
        }

        public List<TaskModel> GetAssignedTickets(string DomainId)
        {
            List<TaskModel> Tickets = new List<TaskModel>();
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= DomainId }
            };
            DataTable dt = BGConn.ExecuteReader("Usp_Get_AssignedTickets", Input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    TaskModel objTicket = new TaskModel();
                    objTicket.SrNo = Convert.ToInt32(dr["SrNo"]);
                    objTicket.RequestId = Convert.ToInt32(dr["RequestId"]);
                    objTicket.CustomerCode =(dr["CustomerCode"]).ToString();
                    objTicket.CustomerName= (dr["CustomerName"]).ToString();
                    objTicket.BGAmount = (dr["BGAmount"]).ToString();
                    objTicket.Status = dr["StatusName"].ToString();
                    objTicket.StatusId = dr["StatusId"].ToString();
                    objTicket.RequestedDate = Convert.ToDateTime(dr["RequestedDate"]);
                    objTicket.RequestPendingUser = dr["AssigneeName"].ToString();
                    objTicket.BGSoftNo = dr["BGSoftwareNo"].ToString();
                    objTicket.NextUserDept = dr["AssigneeDept"].ToString();
                    objTicket.NextApproverLevel = dr["AssigneeLevel"].ToString();
                    Tickets.Add(objTicket);
                }
            }
            return Tickets;
        }

    }
}