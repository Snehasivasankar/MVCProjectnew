using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class LoginInsertCls
    {
        [Required(ErrorMessage = "Enter the username")]
        public string email { set; get; }
        [Required(ErrorMessage = "Enter the password")]
        public string password { get; set; }

        public string msg { set; get; }
        public string Itype { set; get; }
    }
}