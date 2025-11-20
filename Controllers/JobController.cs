using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;

namespace MVCProjectnew.Controllers
{
    public class JobController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: Job
        public ActionResult AddJob_Pageload()
        {
            return View();
        }
        public ActionResult AddJob_Click(JobInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                int regid = Convert.ToInt32(Session["regid"]);

                dbobj.sp_JobReg(regid,clsobj.jobtitle, clsobj.skills, clsobj.qualification, clsobj.experience, clsobj.location, clsobj.salary, clsobj.sdate, clsobj.edate, "Active");

                clsobj.jobmsg = "Successfully inserted";
                return View("AddJob_Pageload", clsobj);


            }
            return View("AddJob_Pageload", clsobj);


        }
    }
}