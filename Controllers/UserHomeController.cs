using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;


namespace MVCProjectnew.Controllers
{
    public class UserHomeController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: UserHome
        public ActionResult UserHome_Pageload()
        {
            var model = getdata(new SearchCls(), "");
            return View(model);
        }
        public ActionResult searchjob_click(SearchCls clsobj)
        {
            string qry = "";
            if(!string.IsNullOrWhiteSpace(clsobj.insertse.Company_name))
            {
                qry += " and Company_name like '%" + clsobj.insertse.Company_name+ "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Job_title))
            {
                qry += " and Job_title like '%" + clsobj.insertse.Job_title + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Qualification))
            {
                qry += " and Qualification like '%" + clsobj.insertse.Qualification+ "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.skills))
            {
                qry += " and skills like '%" + clsobj.insertse.skills + "%'";
            }
            return View("UserHome_Pageload", getdata(clsobj, qry));
        }
        private SearchCls getdata(SearchCls clsobj,string qry)
        {
            using(var con=new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("dbo.sp_Jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new SearchCls();
                while(dr.Read())
                {
                    var jobcls = new jobList();
                    jobcls.Company_id = Convert.ToInt32(dr["Company_id"].ToString());
                    jobcls.Company_name = dr["Company_name"].ToString();
                    jobcls.Job_id = Convert.ToInt32(dr["Job_id"].ToString());

                    jobcls.Job_title = dr["Job_title"].ToString();
                    jobcls.skills = dr["Skills"].ToString();
                    jobcls.Qualification = dr["Qualification"].ToString();
                    jobcls.Experience = dr["Experience"].ToString();
                    jobcls.Location = dr["Location"].ToString();

                    jobcls.Salary = Convert.ToInt32(dr["Salary"].ToString());
                    
                    jobcls.End_date = Convert.ToDateTime(dr["End_date"].ToString());
                    joblist.selectjob.Add(jobcls);
                 

                }
                con.Close();
                return joblist;

            }
        }
    }
}