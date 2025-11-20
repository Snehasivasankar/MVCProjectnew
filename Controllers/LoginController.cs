using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;

namespace MVCProjectnew.Controllers
{
    public class LoginController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return RedirectToAction("UserHome_Pageload","UserHome");
        }
        public ActionResult CompanyHome()
        {
            return RedirectToAction("AddJob_Pageload","Job");
        }
        public ActionResult Login_Click(LoginInsertCls objcls)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_loginCountId(objcls.email, objcls.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_loginId(objcls.email, objcls.password).FirstOrDefault();
                    Session["uid"] = uid;
                    var lt = dbobj.sp_loginType(objcls.email, objcls.password).FirstOrDefault();
                    if (lt == "User")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (lt == "Company")
                    {
                        return RedirectToAction("CompanyHome");
                    }
                }
                else
                {
                    ModelState.Clear();
                    objcls.msg = "Invalid username and password";
                    return View("Login_Pageload", objcls);

                }
            }
            //else
            //{
            //    ModelState.Clear();
            //    objcls.msg = "Invalid login";
            //    return View("Login_Pageload", objcls);
            //}
            return View("Login_Pageload", objcls);
        }
    }
}