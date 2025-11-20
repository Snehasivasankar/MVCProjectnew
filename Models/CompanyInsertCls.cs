using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class CompanyInsertCls
    {
        [Required(ErrorMessage = "Enter Company Name")]
        public string name { set; get; }

        [Required(ErrorMessage = "Enter the phone")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid phonenumber")]
        public long phone { set; get; }
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { set; get; }
        public string website { set; get; }
        public string location { set; get; }
        public string password { get; set; }
        [Compare("password", ErrorMessage = "Password mismatch")]
        public string cpassword { get; set; }
        public string companymsg { get; set; }
    }
}