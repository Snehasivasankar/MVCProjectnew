using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class ApplicationCls
    {
        public int Application_id { set; get; }
        public int User_id { set; get; }
        public int Job_id { set; get; }
        public string Resume { set; get; }
        public DateTime Adddate { set; get; }
        public string Applicationstatus { set; get; }
        public List<jobdetails> selectjobdetails { set; get; } = new List<jobdetails>();


    }
    public class jobdetails
    {
        public int Job_id { get; set; }
        public int Company_id { get; set; }
        public string Company_name { get; set; }
        public string Job_title { get; set; }
        public string Experience { get; set; }
        public long Salary { get; set; }
        public string Qualification { get; set; }
        public string skills { get; set; }
        public string Location { get; set; }
        public System.DateTime End_date { get; set; }
        public string Job_status { get; set; }
    }
}