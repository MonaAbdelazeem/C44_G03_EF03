using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.Models.MtoM
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public List<Course> Courses { get; set; }//Old
        //public List<StudentCourse> StudentsCourses { get; set; }//New

    }
}
