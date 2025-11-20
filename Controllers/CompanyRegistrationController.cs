using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;

namespace MVCProjectnew.Controllers
{
    public class CompanyRegistrationController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: CompanyRegistration
        public ActionResult InsertCompany_Pageload()
        {
            return View();
        }
        public ActionResult InsertCompany_click(CompanyInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();

                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
               
                dbobj.sp_CompanyReg(regid, clsobj.name, clsobj.phone, clsobj.email, clsobj.website, clsobj.location, clsobj.password);
                dbobj.sp_LoginInsert(regid, clsobj.email, clsobj.password, "Company");
                Session["regid"] = regid;
                


                return RedirectToAction("Login_Pageload","Login");
            }

            return View("InsertCompany_Pageload", clsobj);


        }
    }
}