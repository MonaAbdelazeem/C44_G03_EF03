using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.Models.Views
{
    public class DepartmentsAndEmps
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string? EmployeeName { get; set; }
    }
}
