using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class UserInsertCls
    {
        [Required(ErrorMessage = "Enter the First Name")]
        public string fname { set; get; }
        [Required(ErrorMessage = "Enter the Last Name")]
        public string lname { set; get; }
        [Range(18, 50, ErrorMessage = "Enter the age")]
        public int age { get; set; }
        [Required(ErrorMessage = "Enter the address")]
        public string address { set; get; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter valid phone number")]
        public long phone { set; get; }

        [EmailAddress(ErrorMessage = "Enter email address")]
       
        public string email { set; get; }
        [Required(ErrorMessage = "Qualification is required")]

        public string qualification { get; set; }

        [Required(ErrorMessage = "Skills is required")]
        public string skill { get; set; }
        
        public string photo { get; set; }
        [Required(ErrorMessage = "Experence is required")]
        public string experience { get; set; }


        [Required(ErrorMessage = "password is required")]
        public string password { get; set; }

        [Compare("password", ErrorMessage = "Password mismatch")]
        public string cpassword { get; set; }
       
    }
}
    
