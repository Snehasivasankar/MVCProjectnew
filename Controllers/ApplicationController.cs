using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;

namespace MVCProjectnew.Controllers
{
    public class ApplicationController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: Application
        public ActionResult Application_load(int Company_id,int Job_id)
        {
            Session["Company_id"] = Company_id;
            Session["Job_id"] =Job_id;
            //TempData["Job_id"]=Job_id;
            ObjectParameter op = new ObjectParameter("status", typeof(int));
            int userid = Convert.ToInt32(Session["uid"]);
           
            int? result= dbobj.sp_applicationcount(userid).FirstOrDefault();
            int count = result ?? 0;
            if(count==1)
            {
                ViewBag.isapplied = count;

            }
            return View(getdata(Company_id));
         
        }
        public ActionResult Application_click(HttpPostedFileBase file,ApplicationCls clsobj)
        {
            if(ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/NewFolder1");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/NewFolder1", fname);
                    clsobj.Resume = fullpath;
                }
                DateTime currentDate = DateTime.Today;
                clsobj.Adddate = currentDate;
                clsobj.User_id = Convert.ToInt32(Session["uid"]);
                clsobj.Job_id = Convert.ToInt32(Session["Job_id"]);
       
                dbobj.sp_applicationinsert(clsobj.User_id,clsobj.Job_id, clsobj.Resume, clsobj.Adddate, "Applied");
                return RedirectToAction("UserHome_Pageload", "UserHome");
            }
            else
            {
                return View("Application_load", clsobj);
            }

        }
        private ApplicationCls getdata( int Company_id)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_applicationbyid", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@jobid",TempData["jid"]);
                cmd.Parameters.AddWithValue("@Company_id",Company_id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new ApplicationCls();
                while (dr.Read())
                {
                    var jobcls = new jobdetails();

                    jobcls.Company_name = dr["Company_name"].ToString();
                    jobcls.Job_title = dr["Job_title"].ToString();
                    jobcls.skills = dr["Skills"].ToString();
                    jobcls.Qualification = dr["Qualification"].ToString();
                    jobcls.Experience = dr["Experience"].ToString();
                    jobcls.Location = dr["Location"].ToString();

                    jobcls.Salary = Convert.ToInt32(dr["Salary"].ToString());

                    jobcls.End_date = Convert.ToDateTime(dr["End_date"].ToString());
                    joblist.selectjobdetails.Add(jobcls);

                }
                con.Close();
                return joblist;

            }
        }
    }
}