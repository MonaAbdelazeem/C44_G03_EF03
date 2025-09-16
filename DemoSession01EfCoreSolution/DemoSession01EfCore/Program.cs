using DemoSession01EfCore.Data;
using DemoSession01EfCore.Data.DataSeeding;
using DemoSession01EfCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DemoSession01EfCore
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Using Context
            //Version 01
            //CompanyDbContext context = new CompanyDbContext();
            //try
            //{

            //}
            //finally
            //{
            //    context.Dispose();
            //}

            //Version 02
            //using (CompanyDbContext context = new CompanyDbContext())
            //{
            //    //Some Code
            //}


            //Version 03
            //using CompanyDbContext context = new CompanyDbContext(); 
            #endregion


            using CompanyDbContext context = new CompanyDbContext();
            // var res =context.Employees.Where(e => e.Id == 1).FirstOrDefault();
            //context.Database.Migrate();

            #region CRUD
            #region Add
            //Employee emp01=new Employee() {  Name ="Rana" , Age=20 , Salary = 10_000};  //C# Object
            //Employee emp02=new Employee() {  Name ="Mona" , Age=24 , Salary = 5_000};   //C# Object

            //Console.WriteLine(context.Entry(emp01).State);   //Detached
            //Console.WriteLine(context.Entry(emp02).State);   //Detached

            //context.Employees.Add(emp01);
            //context.Set<Employee>().Add(emp01);
            //context.Add(emp01);
            //context.Entry(emp01).State = EntityState.Added;


            //Console.WriteLine(context.Entry(emp01).State);   //Detached
            //Console.WriteLine(context.Entry(emp02).State);   //Detached


            //context.Employees.Add(emp02);
            //context.SaveChanges();

            #endregion

            #region Retreive

            //var employee= (from e in context.Employees
            //               where e.Id==1
            //               select e).FirstOrDefault();


            //if(employee is not null)
            //{
            //    Console.WriteLine(context.Entry(employee).State);
            //    Console.WriteLine($"Id : {employee.Id} , Name : {employee.Name}");
            //}

            #region GetAll
            //var employee = from e in context.Employees
            //                select e;


            //var employee = context.Employees;

            //foreach (var item in employee)
            //{
            //    Console.WriteLine(item?.Name);
            //}

            #endregion

            #endregion



            #region Update 

            //var employee = (from e in context.Employees
            //                where e.Id == 1
            //                select e).FirstOrDefault();


            //if (employee is not null)
            //{
            //    Console.WriteLine(context.Entry(employee).State);//UnChanged

            //    employee.Name = "Mai";//From Rana To Mai

            //    Console.WriteLine(context.Entry(employee).State);//Modified

            //    context.SaveChanges();


            //}



            #endregion

            #region Remove


            //var employee = (from e in context.Employees
            //                where e.Id == 1
            //                select e).FirstOrDefault();


            //if (employee is not null)
            //{
            //    Console.WriteLine(context.Entry(employee).State);//UnChanged
            //    //context.Employees.Remove(employee);
            //    //context.Set<Employee>().Remove(employee);
            //    //context.Remove(employee);
            //    context.Entry(employee).State = EntityState.Deleted;
            //    Console.WriteLine(context.Entry(employee).State);//Deleted

            //    context.SaveChanges();


            //}


            #endregion
            #endregion

            //CompanyDbContextSeed.Seed(context);
            #region EFCORE

            #region Ef Core Not Load Related Data By Default

            //var employee01 = (from e in context.Employees
            //                where e.Id == 1
            //                select e).FirstOrDefault();


            //var employee02 = (from e in context.Employees
            //                  where e.Id == 2
            //                  select e).FirstOrDefault();

            //var employee02WorkDepartment= (from d in context.Departments
            //                               where d.DepartmentId== employee02.DepartmentId
            //                               select d).FirstOrDefault();


            //var employee02ManageDepartment = (from d in context.Departments
            //                                where d.MangerId == employee02.Id
            //                                select d).FirstOrDefault();


            //if (employee01 is not null)
            //{
            //    Console.WriteLine($"Id : {employee01.Id} , Name : {employee01.Name}");
            //    Console.WriteLine($"Work Department Name : {employee01.WorkDepartment?.Name ?? "-No Name-"}");
            //    Console.WriteLine($"Manage Department Name : {employee01.DepartmentToManage?.Name ?? "-No Name-"}");
            //}


            //if (employee02 is not null)
            //{
            //    Console.WriteLine($"Id : {employee02.Id} , Name : {employee02.Name}");
            //    Console.WriteLine($"Work Department Name : {employee02.WorkDepartment?.Name ?? "-No Name-"}");
            //    Console.WriteLine($"Manage Department Name : {employee02.DepartmentToManage?.Name ?? "-No Name-"}");
            //}

            #endregion

            #region Eager Loading


            //var employee01 = context.Employees.Where(e => e.Id == 1)
            //                                  .Include(e => e.DepartmentToManage)//sales
            //                                  .Include(e => e.WorkDepartment)//pr
            //                                  .ThenInclude(d=>d.Manager)//sameh
            //                                  .FirstOrDefault();


            #endregion

            #region Explicit Loading

            //var employee01 = context.Employees.Where(e => e.Id == 1).FirstOrDefault();


            //if (employee01 is not null) {

            //    context.Entry(employee01).Reference(e => e.WorkDepartment).Load();
            //    context.Entry(employee01).Reference(e => e.DepartmentToManage).Load();


            //}


            //var department05 = context.Departments.Where(d => d.DepartmentId == 5).FirstOrDefault();


            //context.Entry(department05).Collection(d => d.Employees).Load();
            //context.Entry(department05).Reference(d => d.Manager).Load();

            #endregion

            #region Lazy Loading

            //var emp= context.Employees.Where(e=>e.Id==1).FirstOrDefault();



            //Console.WriteLine($"Employee :: {emp.Name} , Work At :: {emp.WorkDepartment?.Name}");
            #endregion

            #region Joins (Join , GroupJoin )
            //outer collection(prinipal table)    inner collection
            //var res = context.Employees.Join(context.Departments, e => e.Id, d => d.MangerId ,(emp, dept)=>new {emp,dept} );

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Employee :: {item.emp.Name} ,, Department :: {item.dept.Name}");   
            //}


            //var res = context.Departments.Join(context.Employees, d => d.DepartmentId, e => e.DepartmentId, (dept, emp) =>
            //new
            //{
            //    dept = dept,
            //    emp = emp,
            //});//Work Relation


            //res = from d in context.Departments
            //      join e in context.Employees 
            //      on d.DepartmentId equals e.DepartmentId
            //      select new
            //      {
            //          dept = d,
            //          emp = e,
            //      };//Work Relation


            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Employee :: {item.emp.Name} ,, Department :: {item.dept.Name}");
            //}




            //var res = context.Departments.GroupJoin(context.Employees, d => d.DepartmentId, e => e.DepartmentId,
            //    (dept, employees) => new
            //    {
            //        dept,
            //        employees
            //    }
            //);

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Department :: {item.dept.Name}");
            //    foreach (var emp in item.employees)
            //    {
            //        Console.WriteLine($"................. {emp.Name}");
            //    }
            //}

            //var res = context.Departments.GroupJoin(context.Employees,
            //    d => d.DepartmentId,
            //    e => e.DepartmentId,
            //    (department, employees) => new
            //    {
            //        department,
            //        employees = employees.DefaultIfEmpty()
            //    }).SelectMany(group => group.employees, (group, emp) => new
            //    {
            //        department = group.department,
            //        emp
            //    });







            //foreach (var item in res)
            //{
            //    Console.WriteLine($" Dept Id :: {item.department?.DepartmentId} , Dept Name :: {item.department?.Name} , Emp Name :: {item.emp?.Name}");
            //}


            //Cross Join

            //var res = from d in context.Departments
            //          from e in context.Employees
            //          select new
            //          {
            //              d,
            //              e
            //          };


            //foreach (var item in res)
            //{
            //    Console.WriteLine($" Dept :: {item.d.Name} , Emp :: {item.e.Name}");
            //}



            //var res= context.DepartmentStudents.ToList();
            // foreach (var item in res)
            // {
            //     Console.WriteLine(item.DepartmentName);
            // }
            #endregion 
            #endregion

            var data = context.DepartmentsAndEmps.ToList();
            foreach (var item in data)
            {
                Console.WriteLine($"{item.DepartmentName} ,, {item?.EmployeeName}"); 
            }

        }
    }
}
