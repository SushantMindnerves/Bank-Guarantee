using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Data;
using BG.DAL;

namespace BG.Models
{
    public class MailConfig
    {
        //ApproverDAL objAppdal = new ApproverDAL();
        string EamilId_DeptWise = string.Empty;

        public void SendMailsForApprover(long RequestId, string CurrentUsrName, string CurrentUsrEmail, string NextUserName,
        string NextUserEmail, string NextUserDept, string CurrentUserDept)
        {
            ApproverDAL objAppdal = new ApproverDAL();
            string RequestorEmailId = string.Empty;
            string InitiatorHeadEmailId = string.Empty;
            string mailto = string.Empty;
            string mailCC = string.Empty;
            string mailBCC = string.Empty;
            string RequestDetails = string.Empty;
            string TresuaryDept = string.Empty;
            string IssuedBankDetails_SSC = string.Empty;
            string IssuedBankDetails_Other = string.Empty;
            string SendFileType = string.Empty;

            Boolean IsSSC_IssuedTime = true;
            bool AttachmentSend = false;

            //string BGDept = string.Empty;

            string NXTUserDept = string.Empty;
            List<RequestHistory> objCreatedUser = new List<RequestHistory>();

            MailRequestDetailsModel _BGDetails_Mail = new MailRequestDetailsModel();
            List<MailRequestBankDetailsModel> _BAnkDetails_Mail = new List<MailRequestBankDetailsModel>();


            _BGDetails_Mail = objAppdal.GetMailRequestDetails(RequestId);
            _BAnkDetails_Mail = objAppdal.GetMailRequestBankDetails(RequestId);

            #region RequestDetails
            RequestDetails += "<table width='100%' border='1' cellspacing='0' cellpadding='0' style='font-size: 15px'>";
            RequestDetails += "<tbody><tr align='center' style='background-color:#a8e2fb;'>" +
                "<td><b>BG Software No</b></td><td><b>Company Details </b></td><td><b>Project State</b></td><td><b>Project Site</b></td><td><b>Customer Name</b></td>" +
                "<td><b>Type of BG</b></td><td><b>BG Amount</b></td>" +
                "<td><b>BG Currency</b></td><td><b>Expiry Date</b></td><td><b>Claim Date</b></td><td><b>Purpose of BG Brief</b></td>" +
                "<td><b>BG release Brief</b></td></tr>";
            for (int i = 1; i <= 1; i++)
            {
                RequestDetails += "<tr>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.BGSoftwareNo + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.CompanyName + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.ProjectState + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.ProjectSite + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.CustomerName + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.TypeOfBG + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.BGAmount + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.BGCurrency + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.ExpiryDate + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.ClaimDate + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.PurposeOfBG + "</td>";
                RequestDetails += "<td style='text-align: center'> " + _BGDetails_Mail.BGRelease + "</td></tr>";
                RequestDetails += "</tbody></table>";
            }
            #endregion

            #region Tresuary_BankDetails
            TresuaryDept += "<table id='Tresuray' width='100%' border='1' cellspacing='0' cellpadding='0' style='font-size: 15px'>";
            TresuaryDept += "<tbody><tr align='center' style='background-color:#a8e2fb;'><td><b>Limit</b></td><td><b>Bank Name</b></td><td><b>Branch Name</b></td>" +
                "<td><b>Account Number</b></td><td><b>IFSC Code</b></td><td><b>Beneficiary Name</b></td><td><b>BG Amount</b></td><td><b>Currency</b></td>" +
                "<td><b>Comm. Amount</b><td><b>GST</b></td></td><td><b>Total Comm. Amount</b></td></tr>";
            for (int i = 0; i < _BAnkDetails_Mail.Count; i++)
            {
                TresuaryDept += "<tr>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].Limit + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].BankName + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].BranchName + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].AcountNumber + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].IFSC + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].BeneficiaryName + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].BGAmount + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].BGCurrency + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].CommisionAmount + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].GST + "</td>";
                TresuaryDept += "<td style='text-align: center'> " + _BAnkDetails_Mail[i].TotalCommAmount + "</td></tr>";
            }
            TresuaryDept += "</tbody></table>";
            #endregion

            #region Issued_BankDetails
            if (_BGDetails_Mail.StatusId == 3)
            {
                IssuedBankDetails_SSC += "<table id='Tresuray_SSC' width='100%' border='1' cellspacing='0' cellpadding='0' style='font-size: 15px'>";
                IssuedBankDetails_SSC += "<tbody><tr align='center' style='background-color:#a8e2fb;'><td><b>Limit</b></td><td><b>Bank Name</b></td><td><b>Branch Name</b></td>" +
                    "<td><b>Account Number</b></td><td><b>IFSC Code</b></td><td><b>Beneficiary Name</b></td><td><b>BG Amount</b></td><td><b>Currency</b></td>" +
                    //"<td><b>Comm. Amount</b><td><b>GST</b></td></td><td><b>Total Comm. Amount</b></td>" +
                    "<td><b>BG No</b></td><td><b>Issue Date</b></td><td><b>Actual BG Comm. Amt</b></td><td><b>Expiry Date</b></td><td><b>Claim Date</b></td></tr>";
                for (int k = 0; k < _BAnkDetails_Mail.Count; k++)
                {
                    IssuedBankDetails_SSC += "<tr>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].Limit + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BankName + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BranchName + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].AcountNumber + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].IFSC + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BeneficiaryName + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BGAmount + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BGCurrency + "</td>";
                    //IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].CommisionAmount + "</td>";
                    //IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].GST + "</td>";
                    //IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].TotalCommAmount + "</td>";

                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].BGNo + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].IssueDate + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].ActualBGCommisionAmount + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].ExpiryDate + "</td>";
                    IssuedBankDetails_SSC += "<td style='text-align: center'> " + _BAnkDetails_Mail[k].ClaimDate + "</td></tr>";
                }
                IssuedBankDetails_SSC += "</tbody></table>";

                IssuedBankDetails_Other += "<table id='Tresuray_Other' width='100%' border='1' cellspacing='0' cellpadding='0' style='font-size: 15px'>";
                IssuedBankDetails_Other += "<tbody><tr align='center' style='background-color:#a8e2fb;'><td><b>Bank Name</b></td><td><b>Branch Name</b></td>" +
                    "<td><b>Beneficiary Name</b></td><td><b>BG Amount</b></td><td><b>Currency</b></td>" +
                    "<td><b>BG No</b></td><td><b>Issue Date</b></td><td><b>Expiry Date</b></td><td><b>Claim Date</b></td></tr>";
                for (int M = 0; M < _BAnkDetails_Mail.Count; M++)
                {
                    IssuedBankDetails_Other += "<tr>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BankName + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BranchName + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BeneficiaryName + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BGAmount + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BGCurrency + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].BGNo + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].IssueDate + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].ExpiryDate + "</td>";
                    IssuedBankDetails_Other += "<td style='text-align: center'> " + _BAnkDetails_Mail[M].ClaimDate + "</td></tr>";
                }
                IssuedBankDetails_Other += "</tbody></table>";
            }
            #endregion


            #region Approver Details
            objCreatedUser = objAppdal.GetRequestHistoryDetails(RequestId);
            var Req_Details = objCreatedUser.LastOrDefault();
            RequestorEmailId = Req_Details.EmpEmail;

           
            #endregion

            if (_BGDetails_Mail.StatusId == 2)
            {
                NXTUserDept = NextUserDept.ToString();

                #region Tresuuary Dept Email
                DataTable dtUSerEmail = objAppdal.GetEmailIdDeptWise("Treasury");
                foreach (DataRow drEmail in dtUSerEmail.Rows)
                {
                       string UserEmail = drEmail["ApproverEmail"].ToString();
                        if (EamilId_DeptWise == "")
                        {
                            EamilId_DeptWise = UserEmail;
                        }
                        else
                        {
                            EamilId_DeptWise += "," + UserEmail;
                        }
                }

                #endregion

            }
            else  if (_BGDetails_Mail.StatusId == 3)
            {
                NXTUserDept = NextUserDept.ToString();
            }
            else if (_BGDetails_Mail.StatusId == 4)
            {
                NXTUserDept = NextUserDept.ToString();
            }
            else
            {
                NXTUserDept = NextUserDept.ToString();
            }


            DataTable dt = objAppdal.GetMailTemplates(_BGDetails_Mail.StatusId, NXTUserDept);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string Subject = dr["Subject"].ToString();
                    string mailBody = dr["MBody"].ToString();

                    Subject = Subject.Replace("#BGNO#", _BGDetails_Mail.BGSoftwareNo);

                    mailBody = mailBody.Replace("#NextApproverName#", NextUserName);
                    mailBody = mailBody.Replace("#CurrentApproverName#", CurrentUsrName);
                    mailBody = mailBody.Replace("#DeptName#", NextUserDept); //Next Approver Dept
                    mailBody = mailBody.Replace("#RequestDetails#", RequestDetails);
                    mailBody = mailBody.Replace("#TresuaryDept#", TresuaryDept);
                    mailBody = mailBody.Replace("#QueryRaisedDept#", CurrentUserDept);

                    if (_BGDetails_Mail.StatusId == 3) // Issued Case
                    {
                        mailBody = mailBody.Replace("#IssuedBankDetails_SSC#", IssuedBankDetails_SSC);
                        mailBody = mailBody.Replace("#IssuedBankDetails_Other#", IssuedBankDetails_Other);
                    }

                    if (_BGDetails_Mail.StatusId == 2) //Submit
                    {
                        mailto = NextUserEmail; //Next User
                        mailCC = CurrentUsrEmail + ',' + EamilId_DeptWise; //Requestor, Tresuarry
                    }
                    else if (_BGDetails_Mail.StatusId == 6) //Approved
                    {
                        if(NextUserDept!= "Corporate Finance - Final")
                        {
                            mailto = NextUserEmail; //Next User
                            mailCC = RequestorEmailId + ',' + CurrentUsrEmail; //Requestor, Current User
                        }
                        else
                        {
                            mailto = NextUserEmail; //Next User
                            mailCC = RequestorEmailId + ',' + CurrentUsrEmail+ ','+ ConfigurationManager.AppSettings["SSCTeam"].ToString(); //Requestor, Current User ,SSC Team
                        }
                       
                    }
                    else if(_BGDetails_Mail.StatusId == 4) //Query To Initiator
                    {
                        mailto = NextUserEmail; //Next User
                        mailCC = CurrentUsrEmail; //Current User
                    }
                    else if (_BGDetails_Mail.StatusId == 3) // Closed
                    {
                        AttachmentSend = true;
                        string CorporateFinanceMail = string.Empty;

                        #region All Dept USer Email
                        var InitiatorHeadDetails = objCreatedUser.Find(record => record.CurrUserApproverRole == "Initiator Head");
                        InitiatorHeadEmailId = InitiatorHeadDetails.EmpEmail;

                        DataTable dtUSerEmail = objAppdal.GetEmailIdDeptWise("All Dept");
                        foreach (DataRow drEmail in dtUSerEmail.Rows)
                        {
                            string UserEmail = drEmail["ApproverEmail"].ToString();
                            string DeptName = drEmail["DeptName"].ToString();

                            if (IsSSC_IssuedTime == false)
                            {
                                if (DeptName == "Legal" || DeptName == "Controller")
                                {
                                    if (EamilId_DeptWise == "")
                                    {
                                        EamilId_DeptWise = UserEmail;
                                    }
                                    else
                                    {
                                        EamilId_DeptWise += "," + UserEmail;
                                    }
                                }
                            }

                            if (DeptName == "Corporate Finance - Initial" || DeptName == "Corporate Finance - Final")
                            {
                                if (CorporateFinanceMail == "")
                                {
                                    CorporateFinanceMail = UserEmail;
                                }
                                else
                                {
                                    CorporateFinanceMail += "," + UserEmail;
                                }
                            }
                        }
                        #endregion

                        if (IsSSC_IssuedTime == true)
                        {
                            mailto = ConfigurationManager.AppSettings["SSCTeam"].ToString(); //SSC Team
                            mailCC = CorporateFinanceMail; //CF;
                            IsSSC_IssuedTime = false;
                            SendFileType = "Bank Advice";
                        }
                        else
                      {
                            mailto = EamilId_DeptWise + ','+ InitiatorHeadEmailId+ ',' + RequestorEmailId; //Legal team,  Controller,Initiator Head & initiator
                            mailCC = CorporateFinanceMail; //CF;
                            SendFileType = "Final BG Copy";
                        }

                    }


                    this.SendMail(Subject, mailBody, mailto, mailCC, mailBCC, AttachmentSend, SendFileType, RequestId);
                }
            }

        }

        public bool SendMail(string subject, string body, string mailTO, string mailCC, string mailBCC, bool AttachmentSend,string SendFileType,long RequestId)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
                // TO
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                // CC
                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                // BCC
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailbcc = mailBCC.Split(',');
                    for (int i = 0; i < mailbcc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailbcc[i]))
                            msg.Bcc.Add(Convert.ToString(mailbcc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }

                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                {
                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.Bcc.Clear();
                    msg.To.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailTo"].ToString()));
                    msg.CC.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailCC"].ToString()));
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                if (AttachmentSend == true)
                {
                    string FilePath = ConfigurationManager.AppSettings["FileUpload"].ToString();

                    #region Get FileDetails
                    ApproverDAL AppDAL = new ApproverDAL();
                    DataTable dtFile = AppDAL.GetFileDetails_CF2(SendFileType, RequestId);
                    foreach (DataRow drEmail in dtFile.Rows)
                    {
                        string FileName = drEmail["FileName"].ToString();
                        string combinePath = Path.Combine(FilePath, FileName);
                        System.Net.Mail.Attachment attachment;
                        attachment = new System.Net.Mail.Attachment(combinePath);
                        msg.Attachments.Add(attachment);
                    }
                    #endregion
                }

                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public void SendErrorMail(string BodyMsg)
        //{
        //    string mailto = string.Empty;
        //    string mailCC = string.Empty;
        //    string mailBCC = string.Empty;

        //    string Subject = "Error";
        //    string mailBody = BodyMsg;
        //    mailto = "nanasaheb.mindnerves@suzlon.com";


        //    this.SendMail(Subject, mailBody, mailto, mailCC, mailBCC);


        //}

        

    }
}