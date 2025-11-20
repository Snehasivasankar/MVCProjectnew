using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCProjectnew.Models
{
    public class SearchCls 
    {
        public SearchCls()
        {
            selectjob = new List<jobList>();
            insertse = new jobList();
        }
        public jobList insertse { set; get; }
        public List<jobList> selectjob { set; get; }
    }
    public class jobList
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