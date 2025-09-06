using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeCompare.Mvc5.Models
{
    public class EmployeeDifference
    {
        public int? EmployeeId { get; set; }
        public string Name {  get; set; }
        public string EmailA {  get; set; }
        public string EmailB { get; set; }
        public string DepartmentA { get; set; }
        public string DepartmentB { get; set; }
        public string Status { get; set; }

    }
}