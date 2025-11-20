using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class JobInsertCls
    {
        [Required(ErrorMessage = "Enter the Job title")]
        public string jobtitle { set; get; }
        [Required(ErrorMessage = "Enter the skills")]
        public string skills { get; set; }
        [Required(ErrorMessage = "Enter the Qualification")]
        public string qualification { set; get; }
        [Required(ErrorMessage = "Enter the Experience")]
        public string experience { set; get; }
        [Required(ErrorMessage = "Enter the location")]
        public string location { set; get; }
        [Required(ErrorMessage = "Enter the Salary")]
        public long salary { set; get; }
        [Required(ErrorMessage = "Enter the startdate")]
        public DateTime sdate { set; get; }
        [Required(ErrorMessage = "Enter the enddate")]
        public DateTime edate { set; get; }


        public string jobmsg { set; get; }
    }
}