using BG.DAL;
using BG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Controllers
{
    public class TaskController : Controller
    {
        TaskDAL objTaskDAL;
        public TaskController()
        {
            objTaskDAL = new TaskDAL();
        }
        // GET: Task
        public ActionResult Index()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMessage = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            UserInfo objloginModel = (UserInfo)HttpContext.Session["_UserInfo"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var tickets = objTaskDAL.GetRaisedTickets(objloginModel.DomainID, objloginModel.Name);
            ViewBag.AssineeTickets = objTaskDAL.GetAssignedTickets(objloginModel.DomainID);

            return View(tickets);
        }
    }
}