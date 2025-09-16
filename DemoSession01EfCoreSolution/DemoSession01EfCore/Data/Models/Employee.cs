using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession01EfCore.Data.Models
{   //Mapping Ways : 
    //1) By Convention (Default Behaviour)
    ///internal class Employee // Domain Model / POCO Class
    ///{
    ///    public int Id { get; set; }//Public Numeric Property Named As "Id" Or ClassNameId(EmployeeId)
    ///    public string? Name { get; set; }//Nullable Reference Type : Allow Null (Optional) -> nvarchar(max)
    ///    public double Salary { get; set; }//Required : Non-Nullable Value Type
    ///    public int? Age { get; set; }//Nullable Value Type
    ///}

    //2) Data Annotation {Attributes}
    ///[Table("Employees",Schema ="HR")]
    ///internal class Employee // Domain Model / POCO Class
    ///{
    ///    [Key]
    ///    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    ///    public int Id { get; set; }
    ///    [Column(TypeName ="varchar(50)")]
    ///    [StringLength(50,MinimumLength =10)]
    ///    [MaxLength(50)]
    ///    [MinLength(10)]
    ///    [Length(10,50)]
    ///    [Required(ErrorMessage ="Name Is Required")]
    ///    public string? Name { get; set; }
    ///    [Column(TypeName ="decimal(12,2)")]
    ///    public double Salary { get; set; }
    ///    [Range(22,60)]                    ////Application Validation 
    ///    [AllowedValues(20,30,40)]         ////Application Validation
    ///    [DeniedValues(12,13,14)]          ////Application Validation
    ///    public int? Age { get; set; }
    ///    [EmailAddress]                           ////Application Validation
    ///    [DataType(DataType.EmailAddress)]        ////Application Validation
    ///    public string? Email { get; set; }
    ///    [Phone] //Application Validation
    ///    [DataType(DataType.PhoneNumber)]        ////Application Validation
    ///    public string? PhoneNumber { get; set; }
    ///    [DataType(DataType.Password)]        ////Application Validation
    ///    [RegularExpression("")]
    ///    public string? Password { get; set; }
    ///    [NotMapped]
    ///    public double NetSalary => Salary - (Salary * .2);//Derived Attributed
    ///}

    //3) Fluent APIS --> DbContext {OnModelCreating()}
    //4) Configuration Classes --> Enhanced Fluent APIS

    public class Employee // Domain Model
    {
        public int Id { get; set; }//
        public string? Name { get; set; }//
        public double Salary { get; set; }
        public int? Age { get; set; }//



        #region Work Relationship (1 to many => take the pk of 1 as fk in many)


        //public int? WorkDepartmentDepartmentId { get; set; }//Name_OfNavigationalProperty_NameOfPK
        //public int? DepartmentDepartmentId { get; set; }//Type_OfNavigationalProperty_NameOfPK
        //public int? WorkDepartmentId { get; set; }//Name_OfNavigationalProperty_Id
        public int? DepartmentId { get; set; }//Type_OfNavigationalProperty_Id
        public virtual Department? WorkDepartment { get; set; } 

        #endregion

        #region Manage Relationship (1 to 1 : Manage : take pk of optional as fk in mandatory)


        [InverseProperty(nameof(Department.Manager))]
        public virtual  Department? DepartmentToManage { get; set; }

        #endregion

        #region 1 to 1 Total Participation From Both Sides

        public Address EmpAddress { get; set; }

        #endregion

    }


}

