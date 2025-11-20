using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCProjectnew.Models;

namespace MVCProjectnew.Controllers
{
    public class UserRegController : Controller
    {
        MVC_ProjectEntities dbobj = new MVC_ProjectEntities();
        // GET: UserReg
        public ActionResult UserInsert_Pageload()
        {
            return View();
        }
        public ActionResult UserInsert_click(UserInsertCls clsobj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string name = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/NewFolder1");
                    string pa = Path.Combine(s, name);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\NewFolder1", name);
                    clsobj.photo = fullpath;

                }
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

                dbobj.sp_UserReg(regid, clsobj.fname, clsobj.lname, clsobj.age, clsobj.address, clsobj.phone, clsobj.email, clsobj.qualification, clsobj.skill, clsobj.experience, "Active", clsobj.photo, clsobj.cpassword);
                dbobj.sp_LoginInsert(regid, clsobj.email, clsobj.password, "User");
                Session["regid2"] = regid;
                return RedirectToAction("Login_Pageload","Login");
            }
            return View("UserInsert_Pageload", clsobj);

        }
    }
}

