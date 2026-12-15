using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using NSAPConnector;

namespace BG.DAL
{
    public class CoustomerCodeDetails
    {

        private string dbConnString;
        private string sapDest;
        private string BAPI_CoustomerCodeDetails = "YSD_CUST_DATA";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

       // Get GL Account Details
        public CoustomerCodeDetails(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
           //sapInputPara.Add("", "","","");
        }

        public DataSet GetComanyName()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_CoustomerCodeDetails);
                ds = objERP.GetBAPIData(sapInputPara);
            }
            catch (Exception ex)
            {
                ds = null;
            }
            return ds;
        }

    }


}