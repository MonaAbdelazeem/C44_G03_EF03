using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.Models
{
    public class Department
    {

        public int DepartmentId { get; set; }

        public  required string Name { get; set; }
        public DateOnly CreationDate { get; set; }



        #region Work Relationship (1 to many => take the pk of 1 as fk in many)


        public virtual  List<Employee> Employees { get; set; } //Navigational Property

        #endregion


        #region Manage Relationship (1 to 1 : Manage : take pk of optional as fk in mandatory)

        [ForeignKey(nameof(Manager))]
        public int MangerId { get; set; }
        [InverseProperty(nameof(Employee.DepartmentToManage))]
        //[ForeignKey(nameof(MangerId))]
        public virtual Employee Manager { get; set; }

        #endregion
    }
}
